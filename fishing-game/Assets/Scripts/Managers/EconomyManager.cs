using System;
using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// EconomyManager.cs (TDD Section 6 & 10): "EconomyManager menyimpan saldo uang."
    /// Terpisah dari GameManager: GameManager mencatat statistik SESI (Total Fish,
    /// Money Earned, Biggest Fish untuk Final Score - GDD Section 11), sedangkan
    /// EconomyManager mencatat SALDO yang bisa dibelanjakan di Shop.
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        [SerializeField] private float startingMoney = 0f;

        public float CurrentMoney { get; private set; }

        /// <summary>Untuk UIManager nanti (Hari 5): update tampilan saldo di HUD.</summary>
        public event Action<float> OnMoneyChanged;

        private void Start()
        {
            CurrentMoney = startingMoney;
        }

        /// <summary>
        /// Dipanggil FishingManager saat ikan tertangkap (auto-sell, lihat catatan
        /// desain: MVP tidak punya sistem inventory terpisah).
        /// </summary>
        public void AddMoney(float amount)
        {
            if (amount <= 0f) return;
            CurrentMoney += amount;
            OnMoneyChanged?.Invoke(CurrentMoney);
        }

        /// <summary>
        /// Dipanggil UpgradeManager saat pemain membeli upgrade.
        /// Return false kalau saldo tidak cukup - transaksi dibatalkan.
        /// </summary>
        public bool SpendMoney(float amount)
        {
            if (amount <= 0f) return true;
            if (CurrentMoney < amount)
            {
                Debug.Log($"[EconomyManager] Saldo tidak cukup: butuh ${amount:F0}, punya ${CurrentMoney:F0}");
                return false;
            }

            CurrentMoney -= amount;
            OnMoneyChanged?.Invoke(CurrentMoney);
            return true;
        }
    }
}