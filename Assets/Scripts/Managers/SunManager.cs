using UnityEngine;

namespace PVZ_MVS.Scripts.Managers
{
    public class SunManager : MonoBehaviour
    {
        [SerializeField, Min(0)] private int _startingSun;
        [SerializeField] private int _currentSun;

        public event System.Action<int> OnSunChanged;
        public int CurrentSun => _currentSun;

        private void Awake(){
            _currentSun = _startingSun;
            OnSunChanged?.Invoke(_currentSun);
        }

        [SerializeField, Min(1)] private int _income = 50;
        [SerializeField, Min(1)] private float _interval = 5f;
        private float _elapsed;

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            _elapsed += Time.deltaTime;
            if (_elapsed < _interval) return;
            _elapsed -= _interval;
            AddSun(_income);
        }

        public void AddSun(int sun){
            if(sun < 0){
                return;
            }
            _currentSun += sun;
            OnSunChanged?.Invoke(_currentSun);
        }

        public bool CanAfford(int sun){
            return sun >= 0 && sun <= _currentSun;
        }

        public bool TrySpendSun(int sun){
            if(!CanAfford(sun)){
                return false;
            }
            _currentSun -= sun;
            OnSunChanged?.Invoke(_currentSun);
            return true;
        }

    }
}