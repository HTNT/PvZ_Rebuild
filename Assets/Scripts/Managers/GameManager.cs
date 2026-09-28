using System;
using UnityEngine;

namespace PVZ_MVS.Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private enum GameState
        {
            Preparing,
            Playing,
            Won,
            Lost
        }

        [SerializeField] private WaveManager _waveManager;

        private GameState _state = GameState.Preparing;

        public event Action OnGameWon;
        public event Action OnGameLost;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError(
                    $"Scene chi duoc co mot {nameof(GameManager)}. " +
                    $"Dang huy instance trung lap tren {name}.",
                    this);

                enabled = false;
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            if (Instance != this)
            {
                return;
            }

            if (_waveManager == null)
            {
                Debug.LogError($"{name} chua duoc gan WaveManager.", this);
                return;
            }

            _waveManager.OnAllWavesCompleted += HandleVictory;
        }

        private void OnDisable()
        {
            if (_waveManager != null)
            {
                _waveManager.OnAllWavesCompleted -= HandleVictory;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _state = GameState.Preparing;
        }

        public void StartGame()
        {
            if (Instance != this || _state != GameState.Preparing)
            {
                return;
            }

            _state = GameState.Playing;
            _waveManager.StartWaves();
        }

        private void HandleVictory()
        {
            if (Instance != this || _state != GameState.Playing)
            {
                return;
            }

            _state = GameState.Won;
            Time.timeScale = 0f;
            OnGameWon?.Invoke();
            Debug.Log("You Win");
        }
        public void GameOver()
        {
            if (Instance != this || _state != GameState.Playing)
            {
                return;
            }

            _state = GameState.Lost;
            Time.timeScale = 0f;
            OnGameLost?.Invoke();

            Debug.Log("Game Over");
        }
    }
}
