using PVZ_MVS.Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using PVZ_MVS.Scripts.Managers;

namespace PVZ_MVS.Scripts.UI
{
    internal static class CardStyle
    {
        public static void Apply(TMP_Text name, TMP_Text cost)
        {
            foreach (var text in new[] { name, cost })
            {
                var panel = text.transform.parent;
                panel.GetComponent<Image>().color = new Color32(20, 49, 49, 255);
                panel.GetComponent<LayoutElement>().flexibleHeight = 2.4f;
                text.color = text == cost ? new Color32(255, 223, 105, 255) : Color.white;
                text.fontSizeMin = 12;
                text.fontSizeMax = text == cost ? 24 : 19;
                text.fontStyle = FontStyles.Bold;
            }
        }
    }

    public class PlantSelectionCardUI : MonoBehaviour
    {
        [SerializeField] private PlantData _plantData;
        [SerializeField] private PlantSelectionManager _selectionManager;

        [Header("UI")]
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _costText;
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Button _button;

        [Header("Color")]
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _selectedColor = Color.green;

        public PlantData PlantData => _plantData;

        public void Initialize(
            PlantData plantData,
            PlantSelectionManager selectionManager)
        {
            _plantData = plantData;
            _selectionManager = selectionManager;

            RefreshView();
            RefreshSelectionState(false);
        }

        private void Awake()
        {
            CardStyle.Apply(_nameText, _costText);
            GardenArt.Skin(_backgroundImage, "Paper");
            var layout = GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 14);
            _normalColor = Color.white;
            _selectedColor = new Color(.55f, 1f, .79f);
            _nameText.fontSizeMax = 25;
            _costText.fontSizeMax = 28;
            RefreshView();

            if (_button != null)
            {
                _button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(HandleClick);
            }
        }

        private void HandleClick()
        {
            if (_plantData == null || _selectionManager == null)
            {
                return;
            }

            _selectionManager.TogglePlant(_plantData);
        }

        private void RefreshView()
        {
            if (_plantData == null)
            {
                return;
            }

            if (_iconImage != null)
            {
                _iconImage.preserveAspect = true;
                _iconImage.sprite = _plantData.Icon;
            }

            if (_nameText != null)
            {
                _nameText.text = _plantData.PlantName;
            }

            if (_costText != null)
            {
                _costText.text = _plantData.Cost.ToString();
            }
        }

        public void RefreshSelectionState(bool isSelected)
        {
            if (_backgroundImage != null)
            {
                _iconImage.transform.parent.GetComponent<Image>().color = isSelected
                    ? new Color32(136, 230, 163, 255) : new Color32(255, 245, 206, 255);
                _costText.text = _plantData.Cost.ToString();
                _nameText.color = isSelected ? new Color32(149, 250, 178, 255) : Color.white;
                _backgroundImage.color =
                    isSelected ? _selectedColor : _normalColor;
            }
        }
    }
}
