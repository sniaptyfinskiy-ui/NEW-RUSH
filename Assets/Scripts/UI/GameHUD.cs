using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using NeonRush.InputSystem;
using NeonRush.Vehicles;

namespace NeonRush.UI
{
    public sealed class GameHUD : MonoBehaviour
    {
        private Text speedText;
        private VehicleController car;

        public void Initialize(VehicleController vehicle)
        {
            car = vehicle;
            Canvas canvas = new GameObject("HUD_Canvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            speedText = MakeText(canvas.transform, "0 km/h", new Vector2(0.82f, 0.9f), new Vector2(220, 70), 28);
            MakeButton(canvas.transform, "◀", TouchAction.Left, new Vector2(0.12f, 0.18f));
            MakeButton(canvas.transform, "▶", TouchAction.Right, new Vector2(0.25f, 0.18f));
            MakeButton(canvas.transform, "GAS", TouchAction.Throttle, new Vector2(0.88f, 0.2f));
            MakeButton(canvas.transform, "BRAKE", TouchAction.Brake, new Vector2(0.75f, 0.2f));
            MakeButton(canvas.transform, "HB", TouchAction.Handbrake, new Vector2(0.63f, 0.2f));
            MakeButton(canvas.transform, "CAM", TouchAction.Camera, new Vector2(0.91f, 0.82f));
            MakeButton(canvas.transform, "ENTER / EXIT", TouchAction.Interact, new Vector2(0.5f, 0.12f));
        }

        private void Update()
        {
            if (speedText != null && car != null) speedText.text = Mathf.RoundToInt(car.SpeedKmh) + " km/h";
        }

        private Text MakeText(Transform parent, string value, Vector2 anchor, Vector2 size, int fontSize)
        {
            GameObject go = new GameObject("HUD_Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            return text;
        }

        private void MakeButton(Transform parent, string label, TouchAction action, Vector2 anchor)
        {
            GameObject go = new GameObject("Button_" + action);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(112, 78);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.04f, 0.08f, 0.13f, 0.72f);
            go.AddComponent<TouchButton>().Action = action;
            Text text = MakeText(go.transform, label, new Vector2(0.5f, 0.5f), new Vector2(108, 72), 18);
            text.raycastTarget = false;
        }
    }
}