using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// FishData.cs (TDD Section 5 & 6): Data konfigurasi tiap ikan, disimpan sebagai
    /// ScriptableObject agar balancing bisa dilakukan lewat Inspector (bukan hardcode).
    /// Field sesuai daftar di TDD Section 5. Isi 6 ikan (GDD Section 8) di Hari 3.
    /// </summary>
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

        [Header("Weight (TDD/GDD Section 9)")]
        public float minWeight;
        public float maxWeight;

        [Header("Rarity — dipakai FishManager untuk weighted random (TDD Section 9)")]
        [Tooltip("Bobot relatif kemunculan, contoh awal: Sardine 40, Golden Fish 3 (GDD Section 9)")]
        public float rarityWeight = 1f;

        /// <summary>
        /// Value = BasePrice x WeightMultiplier (GDD Section 9).
        /// Formula placeholder — sesuaikan saat balancing.
        /// </summary>
        public float CalculateValue(float actualWeight)
        {
            if (maxWeight <= minWeight) return basePrice;
            float weightMultiplier = Mathf.InverseLerp(minWeight, maxWeight, actualWeight);
            // Ikan terberat bisa bernilai hingga ~1.5x harga dasar; sesuaikan sesuai selera balancing
            return basePrice * (1f + weightMultiplier * 0.5f);
        }
    }
}