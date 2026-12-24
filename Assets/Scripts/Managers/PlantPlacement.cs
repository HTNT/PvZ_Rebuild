using PVZ_MVS.Scripts.Data;
using PVZ_MVS.Scripts.Grid;
using PVZ_MVS.Scripts.Plants;
using PVZ_MVS.Scripts.RuntimeContext;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PVZ_MVS.Scripts.Managers
{
    public class PlantPlacement : MonoBehaviour
    {
        [SerializeField] private GridManager _gridManager;
        [SerializeField] private ZombieManager _zombieManager;
        [SerializeField] private SunManager _sunManager;

        private readonly System.Collections.Generic.Dictionary<PlantData, float> _readyAt = new();
        public PlantData Selected { get; private set; }
        public bool Shoveling { get; private set; }

        public float Remaining(PlantData card) =>
            _readyAt.TryGetValue(card, out float end) ? Mathf.Max(0, end - Time.time) : 0;

        public bool CanPlant(PlantData card) =>
            card != null && Remaining(card) == 0 && _sunManager.CanAfford(card.Cost);

        public void SelectPlant(PlantData card)
        {
            Shoveling = false;
            Selected = card;
        }

        public void ToggleShovel()
        {
            if (!GameManager.Instance.IsPlaying) return;
            Selected = null;
            Shoveling = !Shoveling;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(1)) SelectPlant(null);
            else if (Input.GetMouseButtonDown(0))
                TryPlaceSelectedPlant(Input.mousePosition,
                    EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());
        }

        public Cell CellAt(Vector3 screenPosition)
        {
            var camera = Camera.main;
            if (camera == null || !camera.pixelRect.Contains(screenPosition)) return null;
            var grid = _gridManager.Grid;
            var pos = grid.GetCellPosition(camera.ScreenToWorldPoint(screenPosition));
            return grid.IsValidCell(pos.y, pos.x) ? grid.GetCell(pos.y, pos.x) : null;
        }

        public void TryPlaceSelectedPlant(Vector3 screenPosition, bool overUI)
        {
            if (overUI || GameManager.Instance == null || !GameManager.Instance.IsPlaying
                || (!Shoveling && Selected == null)) return;
            var cell = CellAt(screenPosition);
            if (cell == null) return;
            if (Shoveling)
            {
                if (!cell.IsOccupied) return;
                // Removal must not trigger a mine's death ability.
                cell.OccupyingPlant.gameObject.SetActive(false);
                Destroy(cell.OccupyingPlant.gameObject);
                cell.ClearPlant();
                Shoveling = false;
                return;
            }

            var card = Selected;
            if (cell.IsOccupied || !CanPlant(card) || card.Prefab == null
                || !card.Prefab.TryGetComponent<Plant>(out var prefab) || prefab.Data != card) return;
            if (!_sunManager.TrySpendSun(card.Cost)) return;
            _readyAt[card] = Time.time + card.Cooldown;
            var plant = Instantiate(prefab, cell.WorldPosition, Quaternion.identity);
            plant.Initialize(new PlantRuntimeContext(_zombieManager, _sunManager, cell.Row));
            cell.SetPlant(plant);
        }
    }
}
