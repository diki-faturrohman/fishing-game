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
        [Header("Waiting Settings (TDD Section 7)")]
        [SerializeField] private float minWaitTime = 2f;
        [SerializeField] private float maxWaitTime = 6f;

        [Header("Bite Reaction Settings (TDD Section 4)")]
        [SerializeField] private float biteReactionWindow = 1f; // detik untuk pemain menekan Space

        public FishingState CurrentState { get; private set; } = FishingState.Idle;

        private Coroutine activeRoutine;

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

                case FishingState.Reeling:
                    // TODO Hari 2: teruskan ke ReelController (hold-to-reel)
                    break;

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

            // TODO Hari 3: FishManager.SelectFish() untuk menentukan ikan yang menggigit
            // Untuk Hari 1, cukup lanjut ke Bite tanpa data ikan spesifik.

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
            // TODO Hari 2: aktifkan ReelController, mulai mini-game tension/progress
            Debug.Log("[FishingManager] Reeling started (mini-game reel belum diimplementasi).");
        }

        /// <summary>
        /// Dipanggil oleh ReelController nanti (Hari 2) saat progress >= 100%.
        /// </summary>
        public void OnCaught()
        {
            if (CurrentState != FishingState.Reeling) return;
            SetState(FishingState.Caught);
            StartCoroutine(ReturnToIdleAfter(1.5f));
        }

        /// <summary>
        /// Dipanggil oleh ReelController nanti (Hari 2) saat tension >= maxTension.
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
            // TODO: broadcast event ke UIManager (mis. event OnStateChanged) supaya
            // FishingUI bisa update Bite Prompt / Tension Bar / Progress Bar (GDD Section 12)
        }
    }
}