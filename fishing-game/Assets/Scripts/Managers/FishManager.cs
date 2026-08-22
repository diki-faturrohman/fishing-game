using System.Collections.Generic;
using UnityEngine;

namespace FishingPanic
{
    public class FishManager : MonoBehaviour
    {
        [Header("Fish Pool")]
        [SerializeField] private List<FishData> fishPool = new List<FishData>();

        [Header("Fallback")]
        [SerializeField] private FishData fallbackFish; 

        [Header("Better Bait")]
        [SerializeField, Range(1f, 3f)] private float rareBaitBonusMultiplier = 1f;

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

            return fishPool[fishPool.Count - 1];
        }

        public float GenerateWeight(FishData fish)
        {
            if (fish == null) return 0f;
            return Random.Range(fish.minWeight, fish.maxWeight);
        }

        private float GetEffectiveWeight(FishData fish)
        {
            if (rareBaitBonusMultiplier <= 1f) return fish.rarityWeight;
            float rarityFactor = Mathf.Clamp01(1f - (fish.rarityWeight / 40f));
            float bonus = 1f + (rareBaitBonusMultiplier - 1f) * rarityFactor;
            return fish.rarityWeight * bonus;
        }

        public void SetBaitBonus(float multiplier)
        {
            rareBaitBonusMultiplier = multiplier;
        }
    }
}