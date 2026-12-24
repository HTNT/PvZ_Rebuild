using PVZ_MVS.Scripts.Data;
using PVZ_MVS.Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PVZ_MVS.Scripts.UI
{
    public class SelectedPlantSlotUI : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _costText;
        [SerializeField] private GameObject _emptyVisual;
        [SerializeField] private GameObject _filledVisual;
        [SerializeField] private Button _button;

        private PlantData _plantData;
        private PlantPlacement _plantPlacement;

        private Image _frame;
        private Image Frame => _frame != null ? _frame : _frame = _iconImage.transform.parent.GetComponent<Image>();

        private void Awake()
        {
            CardStyle.Apply(_nameText, _costText);
            GardenArt.Skin(GetComponent<Image>(), "Paper");
            GetComponent<VerticalLayoutGroup>().padding = new RectOffset(5, 5, 5, 8);
            if (_button != null)
            {
                _button.onClick.AddListener(SelectPlant);
            }
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(SelectPlant);
            }
        }

        public void ShowPreview(PlantData plantData)
        {
            ShowPlant(plantData);
            _plantPlacement = null;

            if (_button != null)
            {
                _button.interactable = false;
            }
        }

        public void LockForGameplay(
            PlantData plantData,
            PlantPlacement plantPlacement)
        {
            ShowPlant(plantData);
            _plantPlacement = plantPlacement;

            if (_button != null)
            {
                _button.interactable = _plantData != null
                    && _plantPlacement != null;
            }
        }

        public void ShowPlant(PlantData plantData)
        {
            if (plantData == null)
            {
                Clear();
                return;
            }

            gameObject.SetActive(true);
            _plantData = plantData;
            Frame.color = Color.white;

            if (_emptyVisual != null)
            {
                _emptyVisual.SetActive(false);
            }

            if (_filledVisual != null)
            {
                _filledVisual.SetActive(true);
            }

            if (_iconImage != null)
            {
                _iconImage.preserveAspect = true;
                _iconImage.enabled = true;
                _iconImage.sprite = plantData.Icon;
            }

            if (_nameText != null)
            {
                _nameText.text = plantData.PlantName;
            }
            if (_costText != null)
            {
                _costText.text = plantData.Cost.ToString();
            }
        }

        public void Clear()
        {
            gameObject.SetActive(false);
            _plantData = null;
            Frame.color = new Color(.13f,.26f,.26f,.7f);
            _plantPlacement = null;

            if (_emptyVisual != null)
            {
                _emptyVisual.SetActive(true);
            }

            if (_filledVisual != null)
            {
                _filledVisual.SetActive(false);
            }

            if (_iconImage != null)
            {
                _iconImage.enabled = false;
                _iconImage.sprite = null;
            }

            if (_nameText != null)
            {
                _nameText.text = string.Empty;
            }

            if (_costText != null)
            {
                _costText.text = string.Empty;
            }

            if (_button != null)
            {
                _button.interactable = false;
            }
        }

        private int _seconds = -1;

        private void Update()
        {
            if (_plantPlacement == null || _plantData == null) return;
            int seconds = Mathf.CeilToInt(_plantPlacement.Remaining(_plantData));
            bool ready = _plantPlacement.CanPlant(_plantData);
            bool selected = _plantPlacement.Selected == _plantData;
            _button.interactable = ready && GameManager.Instance.IsPlaying;
            _iconImage.color = ready ? Color.white : new Color(.48f, .48f, .48f, .7f);
            Frame.color = selected
                ? new Color(.45f, .95f, .65f) : Color.white;
            if (_seconds == seconds) return;
            _seconds = seconds;
            _costText.text = seconds > 0 ? seconds + "s" : _plantData.Cost.ToString();
        }

        private void SelectPlant()
        {
            if (_plantData == null || _plantPlacement == null)
            {
                return;
            }

            _plantPlacement.SelectPlant(_plantData);
        }
    }
}
