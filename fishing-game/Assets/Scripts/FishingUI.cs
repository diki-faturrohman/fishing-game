using UnityEngine;
using UnityEngine.UI;

namespace FishingPanic
{
    /// <summary>
    /// FishingUI.cs (TDD Section 6): "Bite prompt, tension bar, progress bar."
    /// Full event-driven - tidak polling tiap frame kecuali saat reel aktif
    /// (lewat ReelController.OnValuesChanged).
    /// </summary>
    public class FishingUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FishingManager fishingManager;
        [SerializeField] private ReelController reelController;

        [Header("Bite Prompt")]
        [SerializeField] private GameObject bitePromptRoot;

        [Header("Reel Bars - gunakan Image dengan Image Type = Filled")]
        [SerializeField] private GameObject reelBarsRoot;
        [SerializeField] private Image tensionBarFill;
        [SerializeField] private Image progressBarFill;

        private void OnEnable()
        {
            fishingManager.OnStateChanged += HandleStateChanged;
            reelController.OnValuesChanged += HandleReelValuesChanged;
        }

        private void OnDisable()
        {
            fishingManager.OnStateChanged -= HandleStateChanged;
            reelController.OnValuesChanged -= HandleReelValuesChanged;
        }

        private void Start()
        {
            if (bitePromptRoot != null) bitePromptRoot.SetActive(false);
            if (reelBarsRoot != null) reelBarsRoot.SetActive(false);
        }

        private void HandleStateChanged(FishingState state)
        {
            if (bitePromptRoot != null)
                bitePromptRoot.SetActive(state == FishingState.Bite);

            if (reelBarsRoot != null)
                reelBarsRoot.SetActive(state == FishingState.Reeling);
        }

        private void HandleReelValuesChanged()
        {
            if (tensionBarFill != null) tensionBarFill.fillAmount = reelController.TensionNormalized;
            if (progressBarFill != null) progressBarFill.fillAmount = reelController.ProgressNormalized;
        }
    }
}