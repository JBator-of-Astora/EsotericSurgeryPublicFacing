using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class DraggableCharacter : MonoBehaviour, IDragHandler, IEndDragHandler
{   

    public int slotNumber;

    public static event Action<Transform, int> dragEnded;

    public new bool enabled;
    private RectTransform rectTransform;

    void Start() {

        rectTransform = GetComponent<RectTransform>();
    }

    public void OnDrag(PointerEventData eventData) {
        if (enabled) {

            rectTransform.anchoredPosition += eventData.delta;
        }
    }

    public void OnEndDrag(PointerEventData eventData) {

        dragEnded?.Invoke(transform, slotNumber);
    }
}
