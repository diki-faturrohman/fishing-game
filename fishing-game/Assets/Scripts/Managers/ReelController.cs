using System;
using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// ReelController.cs (TDD Section 6): Tension, progress, dan input reel.
    /// Implementasi tabel Input/Kondisi di TDD Section 8, plus aturan
    /// "tension terlalu rendah terlalu lama -> ikan kabur" dari GDD Section 7.4.
    ///
    /// Parameter di bawah ini nilai default untuk Hari 2. Hari 3, saat FishManager
    /// sudah memilih FishData, ganti pemanggilan StartReeling() untuk menerima
    /// FishData dan override reelSpeed/tensionRise/maxTension dari sana
    /// (lihat komentar OverrideFromFishData di bawah).
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        [SerializeField] private FishingManager fishingManager;

        [Header("Tuning Dasar (nanti bisa datang dari FishData - Hari 3)")]
        [SerializeField] private float maxTension = 100f;
        [SerializeField] private float reelSpeed = 25f;        // progress per detik saat Space ditahan
        [SerializeField] private float tensionRise = 30f;       // tension per detik saat Space ditahan
        [SerializeField] private float tensionRecovery = 20f;   // tension per detik saat Space dilepas
        [SerializeField] private float progressDecay = 5f;      // progress per detik saat Space dilepas

        [Header("Fish Aggressiveness (simulasi 'ikan bergerak agresif')")]
        [Tooltip("Tension tambahan per detik dari pergerakan ikan, independen dari input pemain")]
        [SerializeField] private float fishAggressiveness = 4f;

        [Header("Anti-AFK: tension terlalu rendah terlalu lama (GDD Section 7.4)")]
        [SerializeField] private float minSafeTension = 15f;
        [SerializeField] private float lowTensionGraceTime = 2.5f;

        [Header("Audio (GDD Section 14)")]
        [Range(0.5f, 0.95f)]
        [SerializeField] private float tensionWarningThreshold = 0.8f; // % dari maxTension

        public float Tension { get; private set; }
        public float Progress { get; private set; }
        public float TensionNormalized => Mathf.Clamp01(Tension / maxTension);
        public float ProgressNormalized => Mathf.Clamp01(Progress / 100f);
        public bool IsActive { get; private set; }

        /// <summary>Untuk UIManager nanti (Hari 5): update Tension Bar / Progress Bar.</summary>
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

            // Ikan bergerak agresif: tension naik terus sedikit demi sedikit
            // terlepas dari input pemain (TDD Section 8)
            Tension += fishAggressiveness * Time.deltaTime;

            Progress = Mathf.Clamp(Progress, 0f, 100f);
            Tension = Mathf.Clamp(Tension, 0f, maxTension);

            HandleLowTension();
            HandleTensionWarning();

            OnValuesChanged?.Invoke();

            // Kondisi hasil sesuai TDD Section 4 dan Section 8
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
                    // Ikan keluar dari kontrol dan kabur (GDD Section 7.4)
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
            // Suara peringatan hanya sekali per sesi reel, saat tension pertama kali
            // melewati ambang batas (GDD Section 14: "Tension warning")
            if (!hasPlayedTensionWarning && TensionNormalized >= tensionWarningThreshold)
            {
                AudioManager.Instance?.PlayTensionWarning();
                hasPlayedTensionWarning = true;
            }
        }

        /// <summary>
        /// Dipanggil FishingManager saat masuk state Reeling (setelah bite reaction sukses).
        /// </summary>
        public void StartReeling()
        {
            Progress = 0f;
            Tension = maxTension * 0.3f; // mulai dengan sedikit tension, bukan nol
            lowTensionTimer = 0f;
            hasPlayedTensionWarning = false;
            IsActive = true;
            AudioManager.Instance?.PlayReel();
        }

        private void EndReeling()
        {
            IsActive = false;
        }

        /// <summary>
        /// Hari 3: panggil ini sebelum StartReeling() untuk menyesuaikan parameter
        /// reel dengan ikan yang sedang digigit, contoh:
        ///   reelController.OverrideFromFishData(selectedFish);
        ///   reelController.StartReeling();
        /// </summary>
        public void OverrideFromFishData(FishData fish)
        {
            if (fish == null) return;
            maxTension = fish.maxTension;
            fishAggressiveness = fish.pullStrength;
            reelSpeed = fish.moveSpeed > 0 ? fish.moveSpeed : reelSpeed;
        }

        /// <summary>
        /// Hari 4: terapkan efek Better Rod (reelSpeed) dan Stronger Line (maxTension).
        /// Panggil setelah OverrideFromFishData(), sebelum StartReeling().
        /// </summary>
        public void ApplyUpgrades(float rodMultiplier, float lineMultiplier)
        {
            reelSpeed *= rodMultiplier;
            maxTension *= lineMultiplier;
        }
    }
}