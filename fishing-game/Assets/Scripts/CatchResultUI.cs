using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FishingPanic
{
    public class CatchResultUI : MonoBehaviour
    {
        [SerializeField] private FishingManager fishingManager;
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI fishNameText;
        [SerializeField] private TextMeshProUGUI weightText;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private float displayDuration = 1.5f;

        private void OnEnable()
        {
            fishingManager.OnCatchResult += ShowResult;
        }

        private void OnDisable()
        {
            fishingManager.OnCatchResult -= ShowResult;
        }

        private void Start()
        {
            if (root != null) root.SetActive(false);
        }

        private void ShowResult(string fishName, float weight, float value)
        {
            if (fishNameText != null) fishNameText.text = fishName;
            if (weightText != null) weightText.text = $"{weight:F1} kg";
            if (valueText != null) valueText.text = $"${value:F0}";

            if (root != null) root.SetActive(true);

            CancelInvoke(nameof(Hide));
            Invoke(nameof(Hide), displayDuration);
        }

        private void Hide()
        {
            if (root != null) root.SetActive(false);
        }
    }
}