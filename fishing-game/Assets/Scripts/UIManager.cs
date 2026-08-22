using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FishingPanic
{
    public class UIManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EconomyManager economyManager;

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI moneyText;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI fishCountText;

        private void OnEnable()
        {
            economyManager.OnMoneyChanged += HandleMoneyChanged;
            gameManager.OnStatsChanged += HandleStatsChanged;
        }

        private void OnDisable()
        {
            economyManager.OnMoneyChanged -= HandleMoneyChanged;
            gameManager.OnStatsChanged -= HandleStatsChanged;
        }

        private void Start()
        {
            HandleMoneyChanged(economyManager.CurrentMoney);
            HandleStatsChanged();
        }

        private void Update()
        {
            if (timerText == null) return;

            int totalSeconds = Mathf.CeilToInt(gameManager.TimeRemaining);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            timerText.text = $"{minutes}:{seconds:00}";
        }

        private void HandleMoneyChanged(float amount)
        {
            if (moneyText != null) moneyText.text = $"${amount:F0}";
        }

        private void HandleStatsChanged()
        {
            if (fishCountText != null) fishCountText.text = $"Fish: {gameManager.TotalFishCaught}";
        }
    }
}