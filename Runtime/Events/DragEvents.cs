using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace OpusGrade.DailyCarry.Events {

    /// <summary>
    /// Forwards drag events via UnityEvents.
    /// </summary>
    public class DragEvents : MonoBehaviour, IBeginDragHandler, IEndDragHandler {

        public UnityEvent<PointerEventData> onBeginDrag = new();
        public UnityEvent<PointerEventData> onEndDrag = new();
        public void OnBeginDrag(PointerEventData eventData) => onBeginDrag?.Invoke(eventData);
        public void OnEndDrag(PointerEventData eventData) => onEndDrag?.Invoke(eventData);

    }

}