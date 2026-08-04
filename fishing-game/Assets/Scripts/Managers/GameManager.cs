using System;
using UnityEngine;

namespace FishingPanic
{
    /// <summary>
    /// GameManager.cs (TDD Section 6): State global, timer sesi, mulai/akhir sesi.
    /// Untuk MVP: 1 mode - 5 Minute Fishing Session (GDD Section 11).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Session Settings")]
        [SerializeField] private float sessionDuration = 300f; // 5 menit, GDD Section 11

        public float TimeRemaining { get; private set; }
        public bool SessionActive { get; private set; }

        // Statistik akhir sesuai GDD Section 11
        public int TotalFishCaught { get; private set; }
        public float BiggestFishWeight { get; private set; }
        public float MoneyEarned { get; private set; }

        public event Action OnSessionStart;
        public event Action OnSessionEnd;

        /// <summary>Hari 5: UIManager subscribe untuk update Fish Count di HUD.</summary>
        public event Action OnStatsChanged;

        private void Awake()
        {
            // Simple singleton, cukup untuk scope prototype 1-scene
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            StartSession();
        }

        private void Update()
        {
            if (!SessionActive) return;

            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                EndSession();
            }
        }

        public void StartSession()
        {
            TimeRemaining = sessionDuration;
            SessionActive = true;
            TotalFishCaught = 0;
            BiggestFishWeight = 0f;
            MoneyEarned = 0f;

            Debug.Log("[GameManager] Session started.");
            OnSessionStart?.Invoke();
        }

        public void EndSession()
        {
            SessionActive = false;
            Debug.Log($"[GameManager] Session ended. Fish: {TotalFishCaught}, Money: {MoneyEarned}");
            OnSessionEnd?.Invoke();

            // TODO Hari 4+: tampilkan CatchResultUI / final score, panggil SaveManager
        }

        /// <summary>
        /// Dipanggil oleh FishingManager saat ikan berhasil ditangkap (Hari 3-4).
        /// </summary>
        public void RegisterCatch(float value, float weight)
        {
            TotalFishCaught++;
            MoneyEarned += value;
            if (weight > BiggestFishWeight) BiggestFishWeight = weight;
            OnStatsChanged?.Invoke();
        }
    }
}