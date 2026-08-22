using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FishingPanic
{
    public class FinalScoreUI : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private GameObject root;
        [SerializeField] private Button playAgainButton;

        [Header("Statistik Akhir")]
        [SerializeField] private TextMeshProUGUI totalFishText;
        [SerializeField] private TextMeshProUGUI biggestFishText;
        [SerializeField] private TextMeshProUGUI moneyEarnedText;
        [SerializeField] private TextMeshProUGUI finalScoreText;

        private void Awake()
        {
            if (playAgainButton != null)
            {
                playAgainButton.onClick.AddListener(HandlePlayAgain);
            }
        }

        private void OnEnable()
        {
            gameManager.OnSessionEnd += ShowResults;
        }

        private void OnDisable()
        {
            gameManager.OnSessionEnd -= ShowResults;
        }

        private void Start()
        {
            if (root != null) root.SetActive(false);
        }

        private void ShowResults()
        {
            if (totalFishText != null)
                totalFishText.text = $"Total Fish: {gameManager.TotalFishCaught}";

            if (biggestFishText != null)
                biggestFishText.text = $"Biggest Fish: {gameManager.BiggestFishWeight:F1} kg";

            if (moneyEarnedText != null)
                moneyEarnedText.text = $"Money Earned: ${gameManager.MoneyEarned:F0}";

            if (finalScoreText != null)
                finalScoreText.text = $"Final Score: {gameManager.MoneyEarned:F0}";

            if (root != null) root.SetActive(true);

        }

        private void HandlePlayAgain()
        {
            if (root != null) root.SetActive(false);
            gameManager.StartSession();
        }
    }
}