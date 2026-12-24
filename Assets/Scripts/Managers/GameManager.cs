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
            Paused,
            Won,
            Lost
        }

        [SerializeField] private WaveManager _waveManager;

        private GameState _state = GameState.Preparing;

        public bool IsPlaying => _state == GameState.Playing;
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
            _waveManager.OnWaveFailed += GameOver;
        }

        private void OnDisable()
        {
            if (_waveManager != null)
            {
                _waveManager.OnAllWavesCompleted -= HandleVictory;
                _waveManager.OnWaveFailed -= GameOver;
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

        public bool TryStartGame()
        {
            if (Instance != this || _state != GameState.Preparing
                || _waveManager == null || !_waveManager.CanStart())
                return false;

            _state = GameState.Playing;
            _waveManager.StartWaves();
            return true;
        }

        public bool IsPaused => _state == GameState.Paused;
        public WaveManager Waves => _waveManager;

        public void TogglePause()
        {
            if (!IsPlaying && !IsPaused) return;
            _state = IsPlaying ? GameState.Paused : GameState.Playing;
            Time.timeScale = IsPaused ? 0f : 1f;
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
