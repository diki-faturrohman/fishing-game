using UnityEngine;

namespace FishingPanic
{

    [DefaultExecutionOrder(100)]
    public class SaveManager : MonoBehaviour
    {
        private const string KeyMoney = "FishingPanic_Money";
        private const string KeyRodLevel = "FishingPanic_RodLevel";
        private const string KeyLineLevel = "FishingPanic_LineLevel";
        private const string KeyBaitLevel = "FishingPanic_BaitLevel";
        private const string KeyHighScore = "FishingPanic_HighScore";

        [Header("References")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private GameManager gameManager;

        public float HighScore { get; private set; }

        private void Start()
        {
            Load();
            gameManager.OnSessionEnd += HandleSessionEnd;
        }

        private void OnDestroy()
        {
            gameManager.OnSessionEnd -= HandleSessionEnd;
        }

        private void HandleSessionEnd()
        {
            if (gameManager.MoneyEarned > HighScore)
            {
                HighScore = gameManager.MoneyEarned;
                Debug.Log($"[SaveManager] Rekor baru! HighScore = {HighScore:F0}");
            }

            Save();
        }

        public void Load()
        {
            float money = PlayerPrefs.GetFloat(KeyMoney, 0f);
            int rodLevel = PlayerPrefs.GetInt(KeyRodLevel, 0);
            int lineLevel = PlayerPrefs.GetInt(KeyLineLevel, 0);
            int baitLevel = PlayerPrefs.GetInt(KeyBaitLevel, 0);
            HighScore = PlayerPrefs.GetFloat(KeyHighScore, 0f);

            economyManager.SetMoney(money);
            upgradeManager.SetLevels(rodLevel, lineLevel, baitLevel);

            Debug.Log($"[SaveManager] Loaded: Money=${money:F0}, Rod={rodLevel}, Line={lineLevel}, Bait={baitLevel}, HighScore={HighScore:F0}");
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(KeyMoney, economyManager.CurrentMoney);
            PlayerPrefs.SetInt(KeyRodLevel, upgradeManager.RodLevel);
            PlayerPrefs.SetInt(KeyLineLevel, upgradeManager.LineLevel);
            PlayerPrefs.SetInt(KeyBaitLevel, upgradeManager.BaitLevel);
            PlayerPrefs.SetFloat(KeyHighScore, HighScore);
            PlayerPrefs.Save();

            Debug.Log("[SaveManager] Data tersimpan.");
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus) Save();
        }

        public void ClearSaveData()
        {
            PlayerPrefs.DeleteKey(KeyMoney);
            PlayerPrefs.DeleteKey(KeyRodLevel);
            PlayerPrefs.DeleteKey(KeyLineLevel);
            PlayerPrefs.DeleteKey(KeyBaitLevel);
            PlayerPrefs.DeleteKey(KeyHighScore);
            Debug.Log("[SaveManager] Save data dihapus.");
        }
    }
}