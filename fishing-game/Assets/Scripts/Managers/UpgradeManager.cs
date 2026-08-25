using UnityEngine;

namespace FishingPanic
{
    public class UpgradeManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private FishManager fishManager;

        [Header("Better Rod - meningkatkan reel speed (GDD Section 10)")]
        [SerializeField] private int rodLevel = 0;
        [SerializeField] private int maxRodLevel = 5;
        [SerializeField] private float rodBaseCost = 50f;
        [SerializeField] private float rodEffectPerLevel = 0.15f; 

        [Header("Stronger Line - meningkatkan batas maksimum tension (GDD Section 10)")]
        [SerializeField] private int lineLevel = 0;
        [SerializeField] private int maxLineLevel = 5;
        [SerializeField] private float lineBaseCost = 40f;
        [SerializeField] private float lineEffectPerLevel = 0.15f; 

        [Header("Better Bait - meningkatkan peluang ikan langka (GDD Section 10)")]
        [SerializeField] private int baitLevel = 0;
        [SerializeField] private int maxBaitLevel = 5;
        [SerializeField] private float baitBaseCost = 60f;
        [SerializeField] private float baitEffectPerLevel = 0.2f;

        public int RodLevel => rodLevel;
        public int LineLevel => lineLevel;
        public int BaitLevel => baitLevel;

        public float RodMultiplier => 1f + rodLevel * rodEffectPerLevel;
        public float LineMultiplier => 1f + lineLevel * lineEffectPerLevel;
        public float BaitMultiplier => 1f + baitLevel * baitEffectPerLevel;

        public event System.Action OnUpgradeChanged;

        private void Start()
        {
            ApplyBaitEffect();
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
        public float GetCost(UpgradeType type)
        {
            int level = GetLevel(type);
            float baseCost = GetBaseCost(type);
            return Mathf.Round(baseCost * Mathf.Pow(level + 1, 1.5f));
        }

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
                return false; 
            }

            IncrementLevel(type);
            Debug.Log($"[UpgradeManager] {type} dibeli, sekarang level {GetLevel(type)} (harga tadi ${cost:F0}).");
            AudioManager.Instance?.PlayShop();

            if (type == UpgradeType.Bait)
            {
                ApplyBaitEffect();
            }

            OnUpgradeChanged?.Invoke();
            return true;
        }

        private void ApplyBaitEffect()
        {
            fishManager.SetBaitBonus(BaitMultiplier);
        }

        public void SetLevels(int rod, int line, int bait)
        {
            rodLevel = Mathf.Clamp(rod, 0, maxRodLevel);
            lineLevel = Mathf.Clamp(line, 0, maxLineLevel);
            baitLevel = Mathf.Clamp(bait, 0, maxBaitLevel);

            ApplyBaitEffect(); 
            OnUpgradeChanged?.Invoke(); 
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