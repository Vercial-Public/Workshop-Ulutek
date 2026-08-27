using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Workshop
{
    public enum GameState
    {
        Oynaniyor,
        Bitti
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static event Action<int> OnScoreChanged;
        public static event Action<int> OnLivesChanged;
        public static event Action<int> OnGameOver;
        public static event Action<int> OnGameWon;

        [Header("Can")]
        [Tooltip("Baslangic can sayisi")]
        [SerializeField] private int startingLives = 3;

        [Header("Hedef")]
        [Tooltip("Kazanmak icin gereken puan")]
        [SerializeField] private int targetScore = 250;

        [Header("Zorluk")]
        [Tooltip("Kac saniyede bir zorluk artar")]
        [SerializeField] private float difficultyInterval = 10f;

        [Tooltip("Her adimda hiz artisi (%)")]
        [SerializeField] private float speedIncreasePercent = 10f;

        [Tooltip("Her adimda spawn sikligi artisi (%)")]
        [SerializeField] private float spawnRateIncreasePercent = 8f;

        [Tooltip("Maksimum dusme hizi")]
        [SerializeField] private float maxFallSpeed = 10f;

        [Tooltip("Minimum spawn araligi (sn)")]
        [SerializeField] private float minSpawnInterval = 0.7f;

        private int _score;
        private int _lives;

        public GameState Durum { get; private set; } = GameState.Oynaniyor;
        public float FallSpeedMultiplier { get; private set; } = 1f;
        public float SpawnIntervalMultiplier { get; private set; } = 1f;
        public float MaxFallSpeed => maxFallSpeed;
        public float MinSpawnInterval => minSpawnInterval;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _lives = startingLives;
        }

        private void Start()
        {
            OnScoreChanged?.Invoke(_score);
            OnLivesChanged?.Invoke(_lives);

            StartCoroutine(DifficultyLoop());
        }

        private void Update()
        {
            if (Durum != GameState.Bitti)
            {
                return;
            }

            // R ile restart
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ObjeToplandi(ObjectType tur, int puan)
        {
            if (Durum != GameState.Oynaniyor)
            {
                return;
            }

            if (tur == ObjectType.Bomba)
            {
                _lives--;
                OnLivesChanged?.Invoke(_lives);

                if (_lives <= 0)
                {
                    OyunuBitir(kazandi: false);
                }
            }
            else
            {
                _score += puan;
                OnScoreChanged?.Invoke(_score);

                if (_score >= targetScore)
                {
                    OyunuBitir(kazandi: true);
                }
            }
        }

        // Dokulme cezasi
        public void ObjeDokuldu(int puan)
        {
            if (Durum != GameState.Oynaniyor)
            {
                return;
            }

            _score = Mathf.Max(0, _score - puan);
            OnScoreChanged?.Invoke(_score);
        }

        private void OyunuBitir(bool kazandi)
        {
            Durum = GameState.Bitti;

            if (kazandi)
            {
                OnGameWon?.Invoke(_score);
            }
            else
            {
                OnGameOver?.Invoke(_score);
            }
        }

        // Zorluk artisi
        private IEnumerator DifficultyLoop()
        {
            WaitForSeconds bekleme = new WaitForSeconds(difficultyInterval);

            while (Durum == GameState.Oynaniyor)
            {
                yield return bekleme;

                FallSpeedMultiplier *= 1f + speedIncreasePercent / 100f;
                SpawnIntervalMultiplier *= 1f - spawnRateIncreasePercent / 100f;
            }
        }
    }
}
