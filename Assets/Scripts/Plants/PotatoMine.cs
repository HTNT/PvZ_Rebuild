using PVZ_MVS.Scripts.Data;
using PVZ_MVS.Scripts.Projectiles;
using PVZ_MVS.Scripts.Zombies;
using UnityEngine;

namespace PVZ_MVS.Scripts.Plants
{
    public class PotatoMine : Plant
    {
        private bool _detonated;

        private float _readyAt;
        public bool Armed => Time.time >= _readyAt;

        public override void Initialize(RuntimeContext.PlantRuntimeContext context)
        {
            base.Initialize(context);
            _readyAt = Time.time + ((PotatoMineData)Data).TimeGrow;
            GetComponent<SpriteRenderer>().color = Color.gray;
            StartCoroutine(Arm());
        }

        private System.Collections.IEnumerator Arm()
        {
            yield return new WaitUntil(() => Armed);
            GetComponent<SpriteRenderer>().color = Color.white;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryDetonate(other);
        private void OnTriggerStay2D(Collider2D other) => TryDetonate(other);

        private void TryDetonate(Collider2D other)
        {
            if (Armed && other.GetComponentInParent<Zombie>() != null)
                Die();
        }

        protected override void Die()
        {
            if (_detonated) return;
            _detonated = true;

            if (!Armed) { base.Die(); return; }
            var mine = (PotatoMineData)Data;
            var blast = Instantiate(mine.ExplosionPrefab, transform.position, Quaternion.identity);
            blast.GetComponent<Explosion>().Initialize(mine.Damage);
            base.Die();
        }
    }
}
