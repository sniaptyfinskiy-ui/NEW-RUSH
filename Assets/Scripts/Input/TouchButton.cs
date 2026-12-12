using UnityEngine;
using UnityEngine.EventSystems;

namespace NeonRush.InputSystem
{
    public enum TouchAction { Left, Right, Throttle, Brake, Handbrake, Interact, Camera, Menu, Map, Photo, Capture, Lights }

    public sealed class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public TouchAction Action;

        public void OnPointerDown(PointerEventData eventData) => Set(true);
        public void OnPointerUp(PointerEventData eventData) => Set(false);
        public void OnPointerExit(PointerEventData eventData) => Set(false);

        private void Set(bool pressed)
        {
            switch (Action)
            {
                case TouchAction.Left: MobileInput.SetLeft(pressed); break;
                case TouchAction.Right: MobileInput.SetRight(pressed); break;
                case TouchAction.Throttle: MobileInput.Throttle = pressed ? 1f : 0f; break;
                case TouchAction.Brake: MobileInput.Brake = pressed ? 1f : 0f; break;
                case TouchAction.Handbrake: MobileInput.Handbrake = pressed; break;
                case TouchAction.Interact: if (pressed) MobileInput.InteractPressed = true; break;
                case TouchAction.Camera: if (pressed) MobileInput.CameraPressed = true; break;
                case TouchAction.Menu: if (pressed) MobileInput.MenuPressed = true; break;
                case TouchAction.Map: if (pressed) MobileInput.MapPressed = true; break;
                case TouchAction.Photo: if (pressed) MobileInput.PhotoPressed = true; break;
                case TouchAction.Capture: if (pressed) MobileInput.CapturePressed = true; break;
                case TouchAction.Lights: if (pressed) MobileInput.LightsPressed = true; break;
            }
        }
    }
}