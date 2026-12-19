using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Penebusan.Presentation
{
    internal sealed class SlicePanel
    {
        private readonly RectTransform canvas;
        private readonly Font font;

        internal SlicePanel(Transform owner)
        {
            var ui = new GameObject("Stage 1 UI", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = (RectTransform)ui.transform;
            canvas.SetParent(owner, false);
            ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = ui.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (!EventSystem.current)
            {
                var input = new GameObject("Stage 1 UI Input", typeof(EventSystem), typeof(StandaloneInputModule));
                input.transform.SetParent(owner, false);
            }
        }

        internal Image Backdrop(Color color)
        {
            var image = NewImage("Background", color);
            var rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            image.raycastTarget = false;
            return image;
        }

        internal Image Picture(string name, Rect bounds, Color color)
        {
            Image image = NewImage(name, color);
            Place(image.rectTransform, canvas, bounds);
            image.raycastTarget = false;
            return image;
        }

        internal Text Label(string name, Rect bounds, int size)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            Place(label.rectTransform, canvas, bounds);
            label.font = font;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return label;
        }

        internal Button Button(string name, Rect bounds, Action onClick)
        {
            Image image = Picture(name, bounds, new Color(0.24f, 0.31f, 0.44f));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Text text = Label(name + " Label", bounds, 25);
            text.transform.SetParent(image.transform, true);
            text.text = name;
            button.onClick.AddListener(() => onClick());
            return button;
        }

        private Image NewImage(string name, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.rectTransform.SetParent(canvas, false);
            image.color = color;
            return image;
        }

        private static void Place(RectTransform rect, RectTransform parent, Rect bounds)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = bounds.position;
            rect.sizeDelta = bounds.size;
        }
    }
}
