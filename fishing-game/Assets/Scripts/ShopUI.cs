using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FishingPanic
{
    /// <summary>
    /// ShopUI.cs (TDD Section 6): "Tampilan dan pembelian upgrade."
    /// GDD Section 12: "Shop: Daftar upgrade, level, harga, tombol Buy."
    ///
    /// Toggle buka/tutup shop dengan Tab sebagai placeholder - dokumen tidak
    /// merinci kapan/bagaimana shop dibuka (mis. tombol HUD, jeda antar sesi).
    /// Ganti sesuai kebutuhan UX final di Hari 6.
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private GameObject root;

        [Header("Rod Row")]
        [SerializeField] private TextMeshProUGUI rodLevelText;
        [SerializeField] private TextMeshProUGUI rodCostText;
        [SerializeField] private Button rodBuyButton;

        [Header("Line Row")]
        [SerializeField] private TextMeshProUGUI lineLevelText;
        [SerializeField] private TextMeshProUGUI lineCostText;
        [SerializeField] private Button lineBuyButton;

        [Header("Bait Row")]
        [SerializeField] private TextMeshProUGUI baitLevelText;
        [SerializeField] private TextMeshProUGUI baitCostText;
        [SerializeField] private Button baitBuyButton;

        private void Awake()
        {
            rodBuyButton.onClick.AddListener(() => upgradeManager.TryPurchase(UpgradeType.Rod));
            lineBuyButton.onClick.AddListener(() => upgradeManager.TryPurchase(UpgradeType.Line));
            baitBuyButton.onClick.AddListener(() => upgradeManager.TryPurchase(UpgradeType.Bait));
        }

        private void OnEnable()
        {
            upgradeManager.OnUpgradeChanged += Refresh;
        }

        private void OnDisable()
        {
            upgradeManager.OnUpgradeChanged -= Refresh;
        }

        private void Start()
        {
            if (root != null) root.SetActive(false);
            Refresh();
        }

        private void Update()
        {
            // TODO Hari 6: gantikan dengan tombol menu sungguhan, ini placeholder testing
            if (Input.GetKeyDown(KeyCode.Tab) && root != null)
            {
                root.SetActive(!root.activeSelf);
            }
        }

        private void Refresh()
        {
            SetRow(UpgradeType.Rod, rodLevelText, rodCostText, rodBuyButton);
            SetRow(UpgradeType.Line, lineLevelText, lineCostText, lineBuyButton);
            SetRow(UpgradeType.Bait, baitLevelText, baitCostText, baitBuyButton);
        }

        private void SetRow(UpgradeType type, TextMeshProUGUI levelText, TextMeshProUGUI costText, Button buyButton)
        {
            int level = upgradeManager.GetLevel(type);
            int maxLevel = upgradeManager.GetMaxLevel(type);
            bool isMaxed = level >= maxLevel;

            if (levelText != null) levelText.text = $"Lv {level}/{maxLevel}";
            if (costText != null) costText.text = isMaxed ? "MAX" : $"${upgradeManager.GetCost(type):F0}";
            if (buyButton != null) buyButton.interactable = !isMaxed;
        }
    }
}