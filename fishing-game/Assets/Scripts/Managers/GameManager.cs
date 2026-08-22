using System;
using UnityEngine;

namespace FishingPanic
{

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Session Settings")]
        [SerializeField] private float sessionDuration = 300f; 

        public float TimeRemaining { get; private set; }
        public bool SessionActive { get; private set; }
        public int TotalFishCaught { get; private set; }
        public float BiggestFishWeight { get; private set; }
        public float MoneyEarned { get; private set; }

        public event Action OnSessionStart;
        public event Action OnSessionEnd;
        public event Action OnStatsChanged;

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

        }


        public void RegisterCatch(float value, float weight)
        {
            TotalFishCaught++;
            MoneyEarned += value;
            if (weight > BiggestFishWeight) BiggestFishWeight = weight;
            OnStatsChanged?.Invoke();
        }
    }
}