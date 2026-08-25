using System;
using UnityEngine;

namespace FishingPanic
{
    public class EconomyManager : MonoBehaviour
    {
        [SerializeField] private float startingMoney = 0f;

        public float CurrentMoney { get; private set; }

        public event Action<float> OnMoneyChanged;

        private void Start()
        {
            CurrentMoney = startingMoney;
        }

        public void AddMoney(float amount)
        {
            if (amount <= 0f) return;
            CurrentMoney += amount;
            OnMoneyChanged?.Invoke(CurrentMoney);
        }

        public void SetMoney(float amount)
        {
            CurrentMoney = Mathf.Max(0f, amount);
            OnMoneyChanged?.Invoke(CurrentMoney);
        }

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