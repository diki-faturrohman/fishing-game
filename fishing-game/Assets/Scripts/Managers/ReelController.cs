using System;
using UnityEngine;

namespace FishingPanic
{
    public class ReelController : MonoBehaviour
    {
        [SerializeField] private FishingManager fishingManager;

        [Header("Tuning Dasar")]
        [SerializeField] private float maxTension = 100f;
        [SerializeField] private float reelSpeed = 25f;        
        [SerializeField] private float tensionRise = 30f;    
        [SerializeField] private float tensionRecovery = 20f;  
        [SerializeField] private float progressDecay = 5f;     

        [Header("Fish Aggressiveness")]
        [SerializeField] private float fishAggressiveness = 4f;

        [Header("Anti-AFK")]
        [SerializeField] private float minSafeTension = 15f;
        [SerializeField] private float lowTensionGraceTime = 2.5f;

        [Header("Audio")]
        [Range(0.5f, 0.95f)]
        [SerializeField] private float tensionWarningThreshold = 0.8f; 

        public float Tension { get; private set; }
        public float Progress { get; private set; }
        public float TensionNormalized => Mathf.Clamp01(Tension / maxTension);
        public float ProgressNormalized => Mathf.Clamp01(Progress / 100f);
        public bool IsActive { get; private set; }

        public event Action OnValuesChanged;

        private float lowTensionTimer;
        private bool hasPlayedTensionWarning;

        private void Update()
        {
            if (!IsActive) return;

            bool holding = Input.GetKey(KeyCode.Space);

            if (holding)
            {
                Progress += reelSpeed * Time.deltaTime;
                Tension += tensionRise * Time.deltaTime;
            }
            else
            {
                Progress -= progressDecay * Time.deltaTime;
                Tension -= tensionRecovery * Time.deltaTime;
            }


            Tension += fishAggressiveness * Time.deltaTime;

            Progress = Mathf.Clamp(Progress, 0f, 100f);
            Tension = Mathf.Clamp(Tension, 0f, maxTension);

            HandleLowTension();
            HandleTensionWarning();

            OnValuesChanged?.Invoke();

            if (Progress >= 100f)
            {
                EndReeling();
                fishingManager.OnCaught();
            }
            else if (Tension >= maxTension)
            {
                EndReeling();
                fishingManager.OnLineBreak();
            }
        }

        private void HandleLowTension()
        {
            if (Tension < minSafeTension)
            {
                lowTensionTimer += Time.deltaTime;
                if (lowTensionTimer >= lowTensionGraceTime)
                {
                    Debug.Log("[ReelController] Tension terlalu rendah terlalu lama - ikan kabur.");
                    EndReeling();
                    fishingManager.OnLineBreak();
                }
            }
            else
            {
                lowTensionTimer = 0f;
            }
        }

        private void HandleTensionWarning()
        {
            if (!hasPlayedTensionWarning && TensionNormalized >= tensionWarningThreshold)
            {
                AudioManager.Instance?.PlayTensionWarning();
                hasPlayedTensionWarning = true;
            }
        }

        public void StartReeling()
        {
            Progress = 0f;
            Tension = maxTension * 0.3f; 
            lowTensionTimer = 0f;
            hasPlayedTensionWarning = false;
            IsActive = true;
            AudioManager.Instance?.PlayReel();
        }

        private void EndReeling()
        {
            IsActive = false;
        }

        public void OverrideFromFishData(FishData fish)
        {
            if (fish == null) return;
            maxTension = fish.maxTension;
            fishAggressiveness = fish.pullStrength;
            reelSpeed = fish.moveSpeed > 0 ? fish.moveSpeed : reelSpeed;
        }

        public void ApplyUpgrades(float rodMultiplier, float lineMultiplier)
        {
            reelSpeed *= rodMultiplier;
            maxTension *= lineMultiplier;
        }
    }
}