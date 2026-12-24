using PVZ_MVS.Scripts.Zombies;
using UnityEngine;
using PVZ_MVS.Scripts.Grid;

namespace PVZ_MVS.Scripts.Managers
{
    public class GameOverZone : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;

        [SerializeField] private GridManager _gridManager;

        private void Start()
        {
            var grid = _gridManager.Grid;
            var zone = GetComponent<BoxCollider2D>();
            float height = grid.Rows * grid.CellHeight;
            zone.size = new Vector2(zone.size.x, height);
            // Leave room for the front detector to stop at a plant in column zero.
            transform.position = grid.Origin + new Vector3(
                -grid.CellWidth - zone.size.x / 2f, height / 2f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Zombie zombie = other.GetComponentInParent<Zombie>();

            if (zombie == null)
            {
                return;
            }

            _gameManager.GameOver();
        }
    }
}