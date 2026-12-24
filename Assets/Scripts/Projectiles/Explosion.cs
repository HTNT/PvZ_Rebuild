using System.Collections.Generic;
using PVZ_MVS.Scripts.Zombies;
using UnityEngine;

namespace PVZ_MVS.Scripts.Projectiles
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _lifeTime = 1f;
        [SerializeField, Min(0.01f)] private float _radius = 1f;

        public void Initialize(int damage)
        {
            // Resolve damage once. The remaining lifetime is visual only.
            var hit = new HashSet<Zombie>();
            foreach (var collider in Physics2D.OverlapCircleAll(transform.position, _radius))
            {
                var zombie = collider.GetComponentInParent<Zombie>();
                if (zombie != null && hit.Add(zombie))
                    zombie.TakeDamage(damage);
            }
            Destroy(gameObject, _lifeTime);
        }
    }
}
