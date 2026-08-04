using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// UpgradeManager.cs (TDD Section 6 & 10): "UpgradeManager menyimpan level Rod,
    /// Line, dan Bait. Efek upgrade diterapkan ketika sesi memancing dimulai atau
    /// saat ReelController menghitung parameter."
    ///
    /// Formula cost dan besaran efek per level TIDAK dirinci di GDD/TDD (disebut
    /// "balancing" di Section 16) - nilai di bawah adalah starting point yang perlu
    /// kamu tuning sambil playtest, bukan angka final.
    ///
    /// Input testing sementara (angka 1/2/3) disediakan supaya upgrade bisa dites
    /// tanpa ShopUI - gantikan dengan pemanggilan dari tombol ShopUI di Hari 5.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private FishManager fishManager;

        [Header("Better Rod - meningkatkan reel speed (GDD Section 10)")]
        [SerializeField] private int rodLevel = 0;
        [SerializeField] private int maxRodLevel = 5;
        [SerializeField] private float rodBaseCost = 50f;
        [SerializeField] private float rodEffectPerLevel = 0.15f; // +15% reel speed / level

        [Header("Stronger Line - meningkatkan batas maksimum tension (GDD Section 10)")]
        [SerializeField] private int lineLevel = 0;
        [SerializeField] private int maxLineLevel = 5;
        [SerializeField] private float lineBaseCost = 40f;
        [SerializeField] private float lineEffectPerLevel = 0.15f; // +15% max tension / level

        [Header("Better Bait - meningkatkan peluang ikan langka (GDD Section 10)")]
        [SerializeField] private int baitLevel = 0;
        [SerializeField] private int maxBaitLevel = 5;
        [SerializeField] private float baitBaseCost = 60f;
        [SerializeField] private float baitEffectPerLevel = 0.2f; // +20% bonus bobot ikan langka / level

        public int RodLevel => rodLevel;
        public int LineLevel => lineLevel;
        public int BaitLevel => baitLevel;

        /// <summary>Dipakai ReelController.ApplyUpgrades() saat mulai reeling.</summary>
        public float RodMultiplier => 1f + rodLevel * rodEffectPerLevel;
        public float LineMultiplier => 1f + lineLevel * lineEffectPerLevel;
        public float BaitMultiplier => 1f + baitLevel * baitEffectPerLevel;

        private void Start()
        {
            // Efek upgrade diterapkan saat sesi mulai (TDD Section 10)
            ApplyBaitEffect();
        }

        private void Update()
        {
            // TODO Hari 5: hapus, gantikan dengan OnClick tombol Buy di ShopUI
            if (Input.GetKeyDown(KeyCode.Alpha1)) TryPurchase(UpgradeType.Rod);
            if (Input.GetKeyDown(KeyCode.Alpha2)) TryPurchase(UpgradeType.Line);
            if (Input.GetKeyDown(KeyCode.Alpha3)) TryPurchase(UpgradeType.Bait);
        }

        public int GetLevel(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Rod: return rodLevel;
                case UpgradeType.Line: return lineLevel;
                case UpgradeType.Bait: return baitLevel;
                default: return 0;
            }
        }

        public int GetMaxLevel(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Rod: return maxRodLevel;
                case UpgradeType.Line: return maxLineLevel;
                case UpgradeType.Bait: return maxBaitLevel;
                default: return 0;
            }
        }

        /// <summary>
        /// Harga naik tiap level (placeholder formula - balancing menyusul).
        /// </summary>
        public float GetCost(UpgradeType type)
        {
            int level = GetLevel(type);
            float baseCost = GetBaseCost(type);
            return Mathf.Round(baseCost * Mathf.Pow(level + 1, 1.5f));
        }

        /// <summary>
        /// Dipanggil ShopUI (Hari 5) saat tombol Buy ditekan. Untuk sekarang
        /// dipanggil lewat input testing 1/2/3 di Update().
        /// </summary>
        public bool TryPurchase(UpgradeType type)
        {
            int level = GetLevel(type);
            int maxLevel = GetMaxLevel(type);

            if (level >= maxLevel)
            {
                Debug.Log($"[UpgradeManager] {type} sudah level maksimum ({maxLevel}).");
                return false;
            }

            float cost = GetCost(type);
            if (!economyManager.SpendMoney(cost))
            {
                return false; // pesan "saldo tidak cukup" sudah di-log EconomyManager
            }

            IncrementLevel(type);
            Debug.Log($"[UpgradeManager] {type} dibeli, sekarang level {GetLevel(type)} (harga tadi ${cost:F0}).");

            if (type == UpgradeType.Bait)
            {
                ApplyBaitEffect();
            }

            return true;
        }

        private void ApplyBaitEffect()
        {
            fishManager.SetBaitBonus(BaitMultiplier);
        }

        private float GetBaseCost(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Rod: return rodBaseCost;
                case UpgradeType.Line: return lineBaseCost;
                case UpgradeType.Bait: return baitBaseCost;
                default: return 0f;
            }
        }

        private void IncrementLevel(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Rod: rodLevel++; break;
                case UpgradeType.Line: lineLevel++; break;
                case UpgradeType.Bait: baitLevel++; break;
            }
        }
    }
}