using UnityEngine;

namespace PVZ_MVS.Scripts.Data
{
    public abstract class PotatoMineData : PlantData{
        [SerializeField] private int _damage;
        [SerializeField] private float _cooldown;
        [SerializeField] private float _timeGrow;
        [SerializeField] private GameObject _explosionPrefab;

        public int Damage => _damage;
        public float Cooldown => _cooldown;
        public float TimeGrow => _timeGrow;
        public GameObject ExplosionPrefab => _explosionPrefab;

    }
}