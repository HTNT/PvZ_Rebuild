namespace PVZ_MVS.Scripts.Zombies
{
    public class ConeHatZombie : Zombie
    {
        [UnityEngine.SerializeField] private Data.ZombieData _unarmored;

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);
            if (_unarmored != null && CurrentHp <= _unarmored.MaxHp)
                GetComponent<UnityEngine.SpriteRenderer>().sprite = _unarmored.Icon;
        }
    }
}
