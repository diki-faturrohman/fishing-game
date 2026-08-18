using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FishingPanic
{
    /// <summary>
    /// FinalScoreUI.cs: Layar statistik akhir sesi (GDD Section 11).
    /// Muncul otomatis saat GameManager.OnSessionEnd terpicu (timer mencapai 00:00).
    ///
    /// Kalau kamu sudah convert UI lain ke TextMeshPro, ganti tipe field di bawah
    /// dari Text ke TextMeshProUGUI + tambah "using TMPro;", sama seperti ShopUI.
    /// </summary>
    public class FinalScoreUI : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private GameObject root;
        [SerializeField] private Button playAgainButton;

        [Header("Statistik Akhir (GDD Section 11)")]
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

            // Final Score = "skor utama berdasarkan nilai uang" (GDD Section 11)
            if (finalScoreText != null)
                finalScoreText.text = $"Final Score: {gameManager.MoneyEarned:F0}";

            if (root != null) root.SetActive(true);

            // TODO: kalau SaveManager sudah dibangun, bandingkan MoneyEarned dengan
            // HighScore tersimpan (PlayerPrefs) di sini, dan update kalau lebih tinggi.
        }

        private void HandlePlayAgain()
        {
            if (root != null) root.SetActive(false);
            gameManager.StartSession();
            // Catatan: EconomyManager (uang) dan UpgradeManager (level upgrade)
            // sengaja TIDAK direset - progres kamu terbawa ke sesi berikutnya.
        }
    }
}