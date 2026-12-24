using PVZ_MVS.Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PVZ_MVS.Scripts.UI
{
    public class BattleHud : MonoBehaviour
    {
        [SerializeField] private PlantPlacement _placement;
        [SerializeField] private RectTransform _canvas;
        private GameManager _game;
        private WaveManager _waves;
        private Image _tools, _progress, _modal;
        private TMP_Text _waveLabel, _shovel, _banner;
        private SpriteRenderer _ghost;
        private float _hideAt;
        private int _countdown;
        private static readonly Color Ink = new Color32(22, 45, 49, 245);
        private static readonly Color Mint = new Color32(114, 236, 168, 255);

        private static Image Panel(Transform parent, string name, float x, float y,
            float width, float height, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.gameObject.layer = parent.gameObject.layer;
            var rect = image.rectTransform;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            image.color = color;
            return image;
        }

        private static TMP_Text Label(Transform parent, string value, float size)
        {
            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI))
                .GetComponent<TextMeshProUGUI>();
            label.transform.SetParent(parent, false);
            label.gameObject.layer = parent.gameObject.layer;
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.sizeDelta = Vector2.zero;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.raycastTarget = false;
            label.text = value;
            return label;
        }

        private static TMP_Text ActionButton(Transform parent, string title, float x, float y,
            UnityEngine.Events.UnityAction action)
        {
            var image = Panel(parent, title, x, y, 198, 58, Mint);
            GardenArt.Skin(image, title == "Shovel" ? "Honey" : "Mint");
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var label = Label(image.transform, title, 26);
            if (title == "Shovel" || title == "Pause")
            {
                GardenArt.Icon(image.transform, title == "Pause" ? "Pause" : "Spade", -64, 3, 39);
                label.margin = new Vector4(40, 0, 0, 5);
            }
            label.color = Ink;
            return label;
        }

        private void Start()
        {
            _game = GetComponent<GameManager>();
            _waves = _game.Waves;
            _tools = Panel(_canvas, "Battle tools", -249, -84, 458, 144, Ink);
            GardenArt.Skin(_tools, "Frame");
            _tools.rectTransform.anchorMin = _tools.rectTransform.anchorMax = Vector2.one;
            _waveLabel = Label(Panel(_tools.transform, "Wave", 0, 44, 420, 40, Color.clear).transform, "", 26);
            var track = Panel(_tools.transform, "Track", 0, 15, 420, 8, Color.gray);
            _progress = Panel(track.transform, "Progress", -210, 0, 420, 8, Mint);
            _progress.rectTransform.pivot = new Vector2(0, .5f);
            _shovel = ActionButton(_tools.transform, "Shovel", -110, -28, _placement.ToggleShovel);
            ActionButton(_tools.transform, "Pause", 110, -28, _game.TogglePause);
            _banner = Label(Panel(_canvas, "Wave banner", 0, 190, 550, 74, Ink).transform, "", 36);
            GardenArt.Skin(_banner.transform.parent.GetComponent<Image>(), "Frame");
            _banner.transform.parent.GetComponent<Image>().raycastTarget = false;
            _modal = Panel(_canvas, "Pause menu", 0, 0, 0, 0, new Color(0, .06f, .1f, .77f));
            _modal.rectTransform.anchorMin = Vector2.zero;
            _modal.rectTransform.anchorMax = Vector2.one;
            var box = Panel(_modal.transform, "Pause options", 0, 0, 520, 240, Ink);
            GardenArt.Skin(box, "Frame");
            Label(Panel(box.transform, "Title", 0, 50, 400, 72, Color.clear).transform, "Paused", 52);
            ActionButton(box.transform, "Resume", -110, -45, _game.TogglePause);
            ActionButton(box.transform, "Main menu", 110, -45, FindAnyObjectByType<GameResultUI>().ReturnToMainMenu);
            _ghost = new GameObject("Placement preview").AddComponent<SpriteRenderer>();
            _ghost.transform.SetParent(transform);
            _ghost.sortingOrder = 100;
            _waves.OnWaveStarted += Announce;
            _waves.OnProgress += Refresh;
            _tools.gameObject.SetActive(false);
            _modal.gameObject.SetActive(false);
            _banner.transform.parent.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_waves == null) return;
            _waves.OnWaveStarted -= Announce;
            _waves.OnProgress -= Refresh;
        }

        private void Announce(int number)
        {
            _banner.text = number == _waves.WaveCount ? "Final wave!" : $"Wave {number}";
            _hideAt = _waves.PreparationRemaining > 0 ? 0 : Time.time + 1.6f;
            Refresh();
        }

        private void Refresh()
        {
            _waveLabel.text = $"Wave {_waves.CurrentWaveNumber} / {_waves.WaveCount}     Spawned {_waves.Spawned} / {_waves.WaveSize}";
            _progress.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                420f * _waves.Spawned / _waves.WaveSize);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) _game.TogglePause();
            _modal.gameObject.SetActive(_game.IsPaused);
            _tools.gameObject.SetActive(_game.IsPlaying);
            _banner.transform.parent.gameObject.SetActive(_game.IsPlaying && Time.time < _hideAt);
            _ghost.enabled = false;
            if (!_game.IsPlaying) return;
            int seconds = Mathf.CeilToInt(_waves.PreparationRemaining);
            if (seconds != _countdown)
            {
                _countdown = seconds;
                if (seconds > 0)
                    _waveLabel.text = $"First wave in {seconds}s";
                else
                {
                    Refresh();
                    _hideAt = Time.time + 1.6f;
                }
            }
            bool dig = _placement.Shoveling;
            _shovel.text = dig ? "Cancel" : "Shovel";
            var card = _placement.Selected;
            if ((!dig && card == null) || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())) return;
            var cell = _placement.CellAt(Input.mousePosition);
            if (cell == null || (dig && !cell.IsOccupied)) return;
            _ghost.sprite = dig ? cell.OccupyingPlant.Data.Icon : card.Icon;
            _ghost.transform.position = cell.WorldPosition;
            _ghost.color = !dig && !cell.IsOccupied && _placement.CanPlant(card)
                ? new Color(.7f, 1, .8f, .65f) : new Color(1, .25f, .2f, .75f);
            _ghost.enabled = true;
        }
    }
}
