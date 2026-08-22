using System.Collections;
using UnityEngine;

namespace FishingPanic
{
    public class FishingManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ReelController reelController;
        [SerializeField] private FishManager fishManager;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private UpgradeManager upgradeManager;

        [Header("Waiting Settings")]
        [SerializeField] private float minWaitTime = 2f;
        [SerializeField] private float maxWaitTime = 6f;

        [Header("Bite Reaction Settings")]
        [SerializeField] private float biteReactionWindow = 1f;

        public FishingState CurrentState { get; private set; } = FishingState.Idle;

        public event System.Action<FishingState> OnStateChanged;

        public event System.Action<string, float, float> OnCatchResult;

        private Coroutine activeRoutine;
        private FishData currentFish;
        private float currentFishWeight;

        private void Update()
        {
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
                    OnBiteReactionSuccess();
                    break;

                default:
                    break;
            }
        }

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
            yield return null;

            // 2. Waiting
            SetState(FishingState.Waiting);
            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            Debug.Log($"[FishingManager] Waiting {waitTime:F1}s before bite...");
            yield return new WaitForSeconds(waitTime);
            currentFish = fishManager.SelectFish();
            currentFishWeight = fishManager.GenerateWeight(currentFish);
            Debug.Log($"[FishingManager] Fish selected: {currentFish?.fishName} ({currentFishWeight:F1}kg)");

            // 3. Bite
            SetState(FishingState.Bite);
            yield return new WaitForSeconds(biteReactionWindow);

            if (CurrentState == FishingState.Bite)
            {
                SetState(FishingState.Escaped);
                yield return new WaitForSeconds(1.5f); 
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

        public void OnCaught()
        {
            if (CurrentState != FishingState.Reeling) return;
            SetState(FishingState.Caught);

            float value = currentFish != null ? currentFish.CalculateValue(currentFishWeight) : 0f;
            GameManager.Instance.RegisterCatch(value, currentFishWeight);
            economyManager.AddMoney(value);
            Debug.Log($"[FishingManager] Caught {currentFish?.fishName}, weight {currentFishWeight:F1}kg, value ${value:F0}");
            OnCatchResult?.Invoke(currentFish != null ? currentFish.fishName : "Unknown", currentFishWeight, value);

            StartCoroutine(ReturnToIdleAfter(1.5f));
        }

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