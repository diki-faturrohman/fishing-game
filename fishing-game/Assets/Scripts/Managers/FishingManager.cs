using System.Collections;
using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// FishingManager.cs (TDD Section 6): State machine dan alur memancing.
    /// Implementasi pseudocode di TDD Section 7 untuk target Roadmap Hari 1:
    /// scene, player, boat, cast, waiting, bite.
    ///
    /// Reel mini-game sesungguhnya (tension/progress) belum diimplementasi di sini -
    /// itu target Hari 2 (lihat ReelController.cs).
    /// </summary>
    public class FishingManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ReelController reelController;
        [SerializeField] private FishManager fishManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private UpgradeManager upgradeManager;

        [Header("Waiting Settings (TDD Section 7)")]
        [SerializeField] private float minWaitTime = 2f;
        [SerializeField] private float maxWaitTime = 6f;

        [Header("Bite Reaction Settings (TDD Section 4)")]
        [SerializeField] private float biteReactionWindow = 1f; // detik untuk pemain menekan Space

        public FishingState CurrentState { get; private set; } = FishingState.Idle;

        /// <summary>Hari 5: FishingUI dan CatchResultUI subscribe ke sini.</summary>
        public event System.Action<FishingState> OnStateChanged;

        /// <summary>Hari 5: CatchResultUI subscribe untuk menampilkan nama/berat/nilai.</summary>
        public event System.Action<string, float, float> OnCatchResult;

        private Coroutine activeRoutine;
        private FishData currentFish;
        private float currentFishWeight;

        private void Update()
        {
            // Input dasar sesuai TDD Section 12: Space untuk cast / respons bite / reel
            if (Input.GetKeyDown(KeyCode.Space))
            {
                HandleSpacePress();
            }
        }

        private void HandleSpacePress()
        {
            switch (CurrentState)
            {
                case FishingState.Idle:
                    StartFishing();
                    break;

                case FishingState.Bite:
                    // Pemain bereaksi tepat waktu -> lanjut ke Reeling
                    OnBiteReactionSuccess();
                    break;

                // State Reeling sengaja tidak ditangani di sini - ReelController.Update()
                // membaca Input.GetKey(Space) langsung untuk mekanik hold-to-reel.

                default:
                    // Casting / Waiting / Caught / Escaped: input Space diabaikan
                    break;
            }
        }

        /// <summary>
        /// Entry point alur memancing, sesuai pseudocode TDD Section 7.
        /// </summary>
        public void StartFishing()
        {
            if (CurrentState != FishingState.Idle) return;

            if (!GameManager.Instance.SessionActive)
            {
                Debug.Log("[FishingManager] Sesi sudah berakhir - tidak bisa cast lagi.");
                return;
            }

            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(FishingSequence());
        }

        private IEnumerator FishingSequence()
        {
            // 1. Cast
            SetState(FishingState.Casting);
            // TODO Hari 5: trigger animasi cast + cast sound (GDD Section 14)
            yield return null; // placeholder untuk durasi animasi cast

            // 2. Waiting
            SetState(FishingState.Waiting);
            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            Debug.Log($"[FishingManager] Waiting {waitTime:F1}s before bite...");
            yield return new WaitForSeconds(waitTime);

            // FishManager memilih ikan yang akan menggigit (TDD Section 9)
            currentFish = fishManager.SelectFish();
            currentFishWeight = fishManager.GenerateWeight(currentFish);
            Debug.Log($"[FishingManager] Fish selected: {currentFish?.fishName} ({currentFishWeight:F1}kg)");

            // 3. Bite
            SetState(FishingState.Bite);
            // TODO Hari 5: bite feedback visual + audio (GDD Section 7.3)
            yield return new WaitForSeconds(biteReactionWindow);

            // Jika masih di state Bite setelah window habis -> pemain gagal merespons
            if (CurrentState == FishingState.Bite)
            {
                SetState(FishingState.Escaped);
                yield return new WaitForSeconds(1.5f); // durasi tampil hasil "kabur"
                SetState(FishingState.Idle);
            }
        }

        private void OnBiteReactionSuccess()
        {
            SetState(FishingState.Reeling);
            reelController.OverrideFromFishData(currentFish);
            reelController.ApplyUpgrades(upgradeManager.RodMultiplier, upgradeManager.LineMultiplier);
            reelController.StartReeling();
        }

        /// <summary>
        /// Dipanggil oleh ReelController saat progress >= 100%.
        /// </summary>
        public void OnCaught()
        {
            if (CurrentState != FishingState.Reeling) return;
            SetState(FishingState.Caught);

            float value = currentFish != null ? currentFish.CalculateValue(currentFishWeight) : 0f;
            GameManager.Instance.RegisterCatch(value, currentFishWeight);
            economyManager.AddMoney(value); // auto-sell (lihat catatan desain Hari 4)
            Debug.Log($"[FishingManager] Caught {currentFish?.fishName}, weight {currentFishWeight:F1}kg, value ${value:F0}");
            OnCatchResult?.Invoke(currentFish != null ? currentFish.fishName : "Unknown", currentFishWeight, value);

            StartCoroutine(ReturnToIdleAfter(1.5f));
        }

        /// <summary>
        /// Dipanggil oleh ReelController saat tension >= maxTension, atau saat
        /// tension terlalu rendah terlalu lama.
        /// </summary>
        public void OnLineBreak()
        {
            if (CurrentState != FishingState.Reeling) return;
            SetState(FishingState.Escaped);
            StartCoroutine(ReturnToIdleAfter(1.5f));
        }

        private IEnumerator ReturnToIdleAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            SetState(FishingState.Idle);
        }

        private void SetState(FishingState newState)
        {
            Debug.Log($"[FishingManager] {CurrentState} -> {newState}");
            CurrentState = newState;
            OnStateChanged?.Invoke(newState);

            // Audio feedback sesuai GDD Section 14 (null-safe: aman kalau AudioManager belum ada di scene)
            switch (newState)
            {
                case FishingState.Casting: AudioManager.Instance?.PlayCast(); break;
                case FishingState.Bite: AudioManager.Instance?.PlayBite(); break;
                case FishingState.Caught: AudioManager.Instance?.PlayCatch(); break;
                case FishingState.Escaped: AudioManager.Instance?.PlayEscape(); break;
            }
        }
    }
}