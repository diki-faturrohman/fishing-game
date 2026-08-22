using UnityEngine;

namespace FishingPanic
{
    [CreateAssetMenu(fileName = "NewFishData", menuName = "FishingPanic/Fish Data")]
    public class FishData : ScriptableObject
    {
        public string fishName;
        public Sprite fishSprite;

        [Header("Economy")]
        public float basePrice;

        [Header("Reel Behaviour")]
        public float moveSpeed;
        public float pullStrength;
        public float maxTension;

        [Header("Weight")]
        public float minWeight;
        public float maxWeight;

        [Header("Rarity")]
        public float rarityWeight = 1f;

        public float CalculateValue(float actualWeight)
        {
            if (maxWeight <= minWeight) return basePrice;
            float weightMultiplier = Mathf.InverseLerp(minWeight, maxWeight, actualWeight);
            return basePrice * (1f + weightMultiplier * 0.5f);
        }
    }
}