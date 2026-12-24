using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PVZ_MVS.Scripts.UI
{
    internal static class GardenArt
    {
        private static readonly Color Ink = new Color32(19, 54, 54, 255);
        private static readonly Color Cream = new Color32(255, 245, 205, 255);

        private static RectTransform Child(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Place(Transform target, float x, float y, float w, float h)
        {
            var r = (RectTransform)target;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);
            r.anchoredPosition = new Vector2(x, y);
            r.sizeDelta = new Vector2(w, h);
            r.localScale = Vector3.one;
        }

        public static void Skin(Image image, string sprite)
        {
            image.sprite = Resources.Load<Sprite>("GardenUI/" + sprite);
            image.type = Image.Type.Sliced;
            image.color = Color.white;
        }

        public static Image Icon(Transform parent, string sprite, float x, float y, float size)
        {
            var icon = Child(parent, sprite + " icon").gameObject.AddComponent<Image>();
            Place(icon.transform, x, y, size, size);
            icon.sprite = Resources.Load<Sprite>("GardenUI/" + sprite);
            icon.raycastTarget = false;
            return icon;
        }

        private static TMP_Text Text(Transform parent, string value, float y, float width, int size, Color color)
        {
            var label = Child(parent, "Caption").gameObject.AddComponent<TextMeshProUGUI>();
            Place(label.transform, 0, y, width, size * 1.6f);
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = size;
            label.fontStyle = FontStyles.Bold;
            label.color = color;
            label.raycastTarget = false;
            label.text = value;
            return label;
        }

        private static void Action(Transform button, string title, float x, float y, string skin)
        {
            Place(button, x, y, 265, 76);
            Skin(button.GetComponent<Image>(), skin);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            Place(label.transform, 0, 3, 248, 64);
            label.enableAutoSizing = false;
            label.fontSize = 31;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Ink;
            label.text = title;
        }

        public static TMP_Text Selection(Transform panel, Transform pool, Button reset, Button play)
        {
            Place(panel, 0, -75, 1370, 570);
            Skin(panel.GetComponent<Image>(), "Frame");
            panel.Find("PlantSelectingPanel").gameObject.SetActive(false);
            var body = pool.parent;
            Place(body, 0, 0, 1320, 530);
            body.GetComponent<Image>().enabled = false;
            body.Find("Detail").gameObject.SetActive(false);
            var title = body.Find("Title");
            Place(title, 0, 196, 850, 90);
            title.GetComponent<Image>().enabled = false;
            Icon(title, "Leaf", -307, 2, 70);
            Text(title, "Choose your plants", 0, 540, 50, Cream);
            var count = Text(body, "", -102, 1050, 29, Cream);
            Place(pool, 0, 47, 1240, 216);
            pool.GetComponent<Image>().enabled = false;
            var grid = pool.GetComponent<GridLayoutGroup>();
            grid.padding = new RectOffset();
            grid.cellSize = new Vector2(174, 214);
            grid.spacing = new Vector2(24, 0);
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            Action(reset.transform, "Reset", -149, -192, "Paper");
            Action(play.transform, "Start wave", 149, -192, "Honey");
            return count;
        }

        public static void Result(Transform panel, bool won)
        {
            Place(panel.parent, 0, 0, 0, 0);
            panel.parent.GetComponent<Image>().enabled = false;
            Place(panel, 0, 0, 790, 418);
            Skin(panel.GetComponent<Image>(), "Frame");
            Icon(panel, won ? "Medal" : "Leaf", 0, 124, 115);
            Text(panel, won ? "Garden protected!" : "Garden overrun", 5, 750, 58, Cream);
            Action(panel.Find("Restart"), "Play again", -148, -114, "Honey");
            Action(panel.Find("Menu"), "Main menu", 148, -114, "Paper");
        }

        public static void Sun(TMP_Text value)
        {
            var rect = value.rectTransform;
            Place(rect, 113, -79, 202, 108);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            var backing = Child(rect.parent, "Sun meter").gameObject.AddComponent<Image>();
            Place(backing.transform, 113, -79, 202, 108);
            backing.rectTransform.anchorMin = backing.rectTransform.anchorMax = Vector2.up;
            backing.transform.SetSiblingIndex(rect.GetSiblingIndex());
            backing.raycastTarget = false;
            Skin(backing, "Frame");
            Icon(backing.transform, "Sun", -57, 3, 66);
            value.raycastTarget = false;
            value.margin = new Vector4(69, 0, 10, 0);
            value.enableAutoSizing = true;
            value.fontSizeMin = 16;
            value.fontSizeMax = 43;
            value.fontStyle = FontStyles.Bold;
            value.alignment = TextAlignmentOptions.Center;
            value.color = Cream;
        }
    }
}
