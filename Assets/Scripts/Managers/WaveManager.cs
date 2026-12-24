using System;
using PVZ_MVS.Scripts.Data;
using UnityEngine;
using PVZ_MVS.Scripts.Zombies;

namespace PVZ_MVS.Scripts.Managers
{
    public class WaveManager : MonoBehaviour
    {
        private enum WaveState
        {
            Idle,
            Spawning,
            WaitingForClear,
            Complete
        }

        [SerializeField] private ZombieSpawner _zombieSpawner;
        [SerializeField] private ZombieManager _zombieManager;
        [SerializeField] private WaveData[] _waves;

        private WaveState _state = WaveState.Idle;
        private int _currentWaveIndex = -1;
        private int _currentEntryIndex;
        private int _spawnedInCurrentEntry;
        [SerializeField, Min(0)] private float _setupSeconds = 15f;
        private float _spawnTimer;
        public float PreparationRemaining => _currentWaveIndex == 0 && Spawned == 0
            ? Mathf.Max(0f, _spawnTimer) : 0f;

        public int WaveCount => _waves?.Length ?? 0;
        public int CurrentWaveNumber => Mathf.Min(_currentWaveIndex + 1, WaveCount);
        public int Spawned { get; private set; }
        public int WaveSize { get; private set; }
        public event Action OnProgress;
        public bool IsComplete => _state == WaveState.Complete;

        public event Action<int> OnWaveStarted;
        public event Action<int> OnWaveCompleted;
        public event Action OnAllWavesCompleted;

        public event Action OnWaveFailed;

        public bool CanStart()
        {
            if (_state != WaveState.Idle || _zombieSpawner == null
                || !_zombieSpawner.IsReady(_zombieManager)
                || _waves == null || _waves.Length == 0)
            {
                Debug.LogError("Wave setup is incomplete.", this);
                return false;
            }

            foreach (var wave in _waves)
            {
                if (wave == null || wave.SpawnEntries == null || wave.SpawnEntries.Length == 0
                    || Array.Exists(wave.SpawnEntries, InvalidEntry))
                {
                    Debug.LogError($"Invalid wave configuration: {wave}", this);
                    return false;
                }
            }
            return true;
        }

        private static bool InvalidEntry(WaveSpawnEntry entry)
        {
            return entry == null || entry.Count < 1 || entry.SpawnInterval < 0
                || entry.ZombieDatas == null || entry.ZombieDatas.Length == 0
                || Array.Exists(entry.ZombieDatas, data => data == null || data.Prefab == null
                    || !data.Prefab.TryGetComponent<Zombie>(out var zombie) || zombie.Data != data);
        }

        private void FailWave()
        {
            enabled = false;
            OnWaveFailed?.Invoke();
        }

        private void Update(){
            if (Time.timeScale == 0f) return;
            if (_state == WaveState.Spawning){
                HandleSpawning();
                return;
            }

            if (_state == WaveState.WaitingForClear){
                HandleWaitingForClear();
            }
        }

        public void StartWaves(){
            if (_state != WaveState.Idle){
                return;
            }

            if (_zombieSpawner == null || _zombieManager == null || _waves == null){
                Debug.LogError("WaveManager chua duoc cau hinh day du.");
                return;
            }

            BeginNextWave();
        }

        private void HandleSpawning(){
            if (_zombieSpawner == null || _zombieManager == null)
            {
                Debug.LogError("Spawn wave that bai.");
                FailWave();
                return;
            }
            _spawnTimer -= Time.deltaTime;

            if (_spawnTimer > 0f){
                return;
            }

            WaveSpawnEntry entry =
                _waves[_currentWaveIndex].SpawnEntries[_currentEntryIndex];

            if (entry.ZombieDatas == null || entry.ZombieDatas.Length == 0)
            {
                Debug.LogError("WaveSpawnEntry chua co ZombieData.");
                FailWave();
                return;
            }
            ZombieData randomZombieData = entry.ZombieDatas[
            UnityEngine.Random.Range(0, entry.ZombieDatas.Length)];


            if (_zombieSpawner == null || !_zombieSpawner.SpawnRandomZombie(randomZombieData))
            {
                Debug.LogError("Spawn wave that bai.");
                FailWave();
                return;
            }

            _spawnedInCurrentEntry++;
            Spawned++;
            OnProgress?.Invoke();

            if (_spawnedInCurrentEntry < entry.Count){
                _spawnTimer = entry.SpawnInterval;
                return;
            }

            _currentEntryIndex++;
            _spawnedInCurrentEntry = 0;
            _spawnTimer = 0f;

            if (_currentEntryIndex >= _waves[_currentWaveIndex].SpawnEntries.Length){
                _state = WaveState.WaitingForClear;
            }
        }

        private void HandleWaitingForClear(){
            if (_zombieManager.ActiveZombieCount > 0){
                return;
            }

            OnWaveCompleted?.Invoke(CurrentWaveNumber);
            BeginNextWave();
        }

        private void BeginNextWave(){
            _currentWaveIndex++;

            if (_currentWaveIndex >= _waves.Length){
                _state = WaveState.Complete;
                OnAllWavesCompleted?.Invoke();
                return;
            }

            WaveData wave = _waves[_currentWaveIndex];

            if (wave == null
                || wave.SpawnEntries == null
                || wave.SpawnEntries.Length == 0){
                Debug.LogError($"Wave {CurrentWaveNumber} khong co spawn entry.");
                FailWave();
                return;
            }

            Spawned = 0;
            WaveSize = 0;
            foreach (var entry in wave.SpawnEntries) WaveSize += entry.Count;
            _currentEntryIndex = 0;
            _spawnedInCurrentEntry = 0;
            _spawnTimer = _currentWaveIndex == 0 ? _setupSeconds : 0f;
            _state = WaveState.Spawning;

            OnWaveStarted?.Invoke(CurrentWaveNumber);
        }
    }
}
