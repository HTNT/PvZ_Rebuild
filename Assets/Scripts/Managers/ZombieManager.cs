using System.Collections.Generic;
using PVZ_MVS.Scripts.Zombies;
using UnityEngine;

namespace PVZ_MVS.Scripts.Managers
{
    public class ZombieManager : MonoBehaviour{
        [SerializeField, Min(1)] private int _laneCount = 5;

        private List<Zombie>[] _zombiesByLane;

        public int LaneCount => _laneCount;

        public int ActiveZombieCount{
            get{
                int count = 0;

                for (int lane = 0; lane < _zombiesByLane.Length; lane++){
                    List<Zombie> zombies = _zombiesByLane[lane];

                    for (int index = zombies.Count - 1; index >= 0; index--){
                        if (zombies[index] == null){
                            zombies.RemoveAt(index);
                            continue;
                        }

                        count++;
                    }
                }

                return count;
            }
        }

        private void Awake(){
            _zombiesByLane = new List<Zombie>[_laneCount];

            for (int lane = 0; lane < _laneCount; lane++){
                _zombiesByLane[lane] = new List<Zombie>();
            }
        }

        public void RegisterZombie(Zombie zombie, int lane){
            if (!IsValidLane(lane) || zombie == null){
                return;
            }

            List<Zombie> zombies = _zombiesByLane[lane];
            if (!zombies.Contains(zombie)){
                zombies.Add(zombie);
            }
        }

        public void UnregisterZombie(Zombie zombie, int lane){
            if (!IsValidLane(lane) || zombie == null){
                return;
            }

            _zombiesByLane[lane].Remove(zombie);
        }

        public bool HasTargetAhead(int lane, float x, float range){
            if (!IsValidLane(lane)){
                return false;
            }

            List<Zombie> zombieLane = _zombiesByLane[lane];

            for (int i = zombieLane.Count - 1; i >= 0; i--){
                var zombie = zombieLane[i];
                if (zombie == null){
                    zombieLane.RemoveAt(i);
                    continue;
                }
                float distance = zombie.transform.position.x - x;
                if (zombie.CurrentHp > 0 && distance >= 0 && (range <= 0 || distance <= range))
                    return true;
            }

            return false;
        }

        public Zombie GetFirstZombieInLane(int lane){
            if (!IsValidLane(lane)){
                return null;
            }

            List<Zombie> zombies = _zombiesByLane[lane];
            Zombie firstZombie = null;
            float closestX = float.MaxValue;

            for (int index = zombies.Count - 1; index >= 0; index--){
                Zombie zombie = zombies[index];
                if (zombie == null){
                    zombies.RemoveAt(index);
                    continue;
                }

                if (zombie.transform.position.x < closestX){
                    closestX = zombie.transform.position.x;
                    firstZombie = zombie;
                }
            }

            return firstZombie;
        }

        private bool IsValidLane(int lane){
            return lane >= 0 && lane < _laneCount;
        }
    }
}
