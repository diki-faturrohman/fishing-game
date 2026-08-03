using System.Collections.Generic;
using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// FishManager.cs (TDD Section 6): Pemilihan ikan dan data tangkapan.
    /// Weighted random sederhana sesuai TDD Section 9: setiap FishData punya
    /// rarityWeight sendiri (contoh bobot awal: Sardine 40, Golden Fish 3).
    ///
    /// Error handling sesuai TDD Section 14: "Jika FishData kosong, gunakan
    /// fallback Sardine."
    /// </summary>
    public class FishManager : MonoBehaviour
    {
        [Header("Fish Pool - isi 6 FishData sesuai GDD Section 8")]
        [SerializeField] private List<FishData> fishPool = new List<FishData>();

        [Header("Fallback (TDD Section 14)")]
        [SerializeField] private FishData fallbackFish; // assign asset Sardine di Inspector

        [Header("Hari 4: Better Bait upgrade akan memanggil ini untuk memiringkan bobot")]
        [SerializeField, Range(1f, 3f)] private float rareBaitBonusMultiplier = 1f;

        /// <summary>
        /// Memilih satu FishData secara weighted random dari fishPool.
        /// Bobot lebih tinggi = lebih sering muncul (TDD Section 9).
        /// </summary>
        public FishData SelectFish()
        {
            if (fishPool == null || fishPool.Count == 0)
            {
                Debug.LogWarning("[FishManager] fishPool kosong - menggunakan fallback (TDD Section 14).");
                return fallbackFish;
            }

            float totalWeight = 0f;
            foreach (var fish in fishPool)
            {
                totalWeight += GetEffectiveWeight(fish);
            }

            if (totalWeight <= 0f)
            {
                Debug.LogWarning("[FishManager] Total bobot 0 - menggunakan fallback.");
                return fallbackFish != null ? fallbackFish : fishPool[0];
            }

            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;

            foreach (var fish in fishPool)
            {
                cumulative += GetEffectiveWeight(fish);
                if (roll <= cumulative)
                {
                    return fish;
                }
            }

            // Fallback pengaman kalau ada floating point edge-case
            return fishPool[fishPool.Count - 1];
        }

        /// <summary>
        /// Menentukan berat aktual ikan yang tertangkap, di antara minWeight-maxWeight (GDD Section 9).
        /// </summary>
        public float GenerateWeight(FishData fish)
        {
            if (fish == null) return 0f;
            return Random.Range(fish.minWeight, fish.maxWeight);
        }

        /// <summary>
        /// Bobot efektif ikan langka dinaikkan sedikit saat rarityWeight kecil
        /// (ikan langka), dikalikan bonus dari Better Bait (Hari 4, TDD Section 10).
        /// Ikan umum (rarityWeight besar) tidak terlalu terpengaruh.
        /// </summary>
        private float GetEffectiveWeight(FishData fish)
        {
            if (rareBaitBonusMultiplier <= 1f) return fish.rarityWeight;

            // Semakin kecil rarityWeight (semakin langka), semakin besar dampak bonus bait
            float rarityFactor = Mathf.Clamp01(1f - (fish.rarityWeight / 40f));
            float bonus = 1f + (rareBaitBonusMultiplier - 1f) * rarityFactor;
            return fish.rarityWeight * bonus;
        }

        /// <summary>
        /// Dipanggil UpgradeManager (Hari 4) saat level Better Bait naik.
        /// </summary>
        public void SetBaitBonus(float multiplier)
        {
            rareBaitBonusMultiplier = multiplier;
        }
    }
}