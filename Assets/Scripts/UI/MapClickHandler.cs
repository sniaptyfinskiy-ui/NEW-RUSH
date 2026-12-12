using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NeonRush.UI
{
    public sealed class MapClickHandler : MonoBehaviour, IPointerClickHandler
    {
        public RectTransform MapRect;
        public Action<Vector2> OnMapClicked;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (MapRect == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                MapRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                OnMapClicked?.Invoke(localPoint);
            }
        }
    }
}