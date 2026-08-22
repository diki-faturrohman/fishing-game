using UnityEngine;

namespace FishingPanic
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip bgmLoop;
        [SerializeField] private AudioClip castSound;
        [SerializeField] private AudioClip biteSound;
        [SerializeField] private AudioClip reelSound;
        [SerializeField] private AudioClip tensionWarningSound;
        [SerializeField] private AudioClip catchSound;
        [SerializeField] private AudioClip escapeSound;
        [SerializeField] private AudioClip shopSound;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            PlayBGM();
        }

        public void PlayBGM()
        {
            if (bgmSource == null || bgmLoop == null) return;
            bgmSource.clip = bgmLoop;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        public void PlayCast() => PlaySfx(castSound);
        public void PlayBite() => PlaySfx(biteSound);
        public void PlayReel() => PlaySfx(reelSound);
        public void PlayTensionWarning() => PlaySfx(tensionWarningSound);
        public void PlayCatch() => PlaySfx(catchSound);
        public void PlayEscape() => PlaySfx(escapeSound);
        public void PlayShop() => PlaySfx(shopSound);

        private void PlaySfx(AudioClip clip)
        {
            if (sfxSource == null || clip == null) return;
            sfxSource.PlayOneShot(clip);
        }
    }
}