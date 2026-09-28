using UnityEngine;
using PVZ_MVS.Scripts.Interfaces;
using PVZ_MVS.Scripts.Managers;
using PVZ_MVS.Scripts.Data;
using PVZ_MVS.Scripts.Projectiles;
using PVZ_MVS.Scripts.RuntimeContext;

namespace PVZ_MVS.Scripts.Plants
{
    public class PotatoMine : Plant
    {
        private bool _isInitialized;
        //private enum _state;
        private int _damage;

        protected PotatoMineData PotatoMineData => (PotatoMineData)Data;

        public override void Initialize(PlantRuntimeContext context){
            base.Initialize(context);
            _isInitialized = true;
            
        }

        private void Update(){
            if(_isInitialized){
                return;
            }
        }
        protected override void Die(){
            Blast();
            Destroy(gameObject);
        }
        private void Blast(){
            GameObject explosionObject = Instantiate(
                PotatoMineData.ExplosionPrefab,
                transform.position,
                Quaternion.identity);

            Explosion explosion = explosionObject.GetComponent<Explosion>();

            if (explosion == null)
            {
                Debug.LogError("Projectile prefab cần có component Projectile.");
                Destroy(explosionObject);
                return;
            }

            explosion.Initialize(PotatoMineData.Damage);
        }

        protected virtual void OnTriggerEnter2D(Collider2D collider){
            Die();
        }
    }
}