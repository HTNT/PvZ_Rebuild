using UnityEngine;
using PVZ_MVS.Scripts.Interfaces;
namespace PVZ_MVS.Scripts.Projectiles
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _lifeTime = 2f;
        private int _damaged;

        public int Damage => _damaged;

        public virtual void Initialize(int damage){
                _damaged = damage;
            }
        private void Start(){
            Destroy(gameObject, _lifeTime);
        }
        protected virtual void Update(){

        }

        protected virtual void OnTriggerEnter2D(Collider2D collider){
            Component[] components = collider.GetComponents<Component>();
            

            foreach (Component component in components)
            {
                IDamageable damageable = component.GetComponent<IDamageable>();
                if(!component.CompareTag("Zombie")){
                    continue;
                }
                if (damageable == null)
                {
                    continue;
                }
                damageable.TakeDamage(_damaged);
                Debug.Log(component.GetType().Name);
            }
            
            Destroy(gameObject);
        }
    }
}