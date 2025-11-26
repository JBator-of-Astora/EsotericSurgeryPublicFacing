using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{

    public Image validOverlay;
    public Image invalidOverlay;

    public int slotNumber;
    public static event Action<int> slotHovered;
    public static event Action<int> slotClicked;

    public void OnPointerEnter(PointerEventData eventData) {

        slotHovered?.Invoke(slotNumber);
    }

    public void OnPointerExit(PointerEventData eventData) {
        
        slotHovered?.Invoke(-10);
    }

    public void OnPointerClick(PointerEventData eventData) {

        slotClicked?.Invoke(slotNumber);
    }

    public void TurnAllOff() {

        validOverlay.enabled = false;
        invalidOverlay.enabled = false;
    }

    public void ValidOverlay() {

        validOverlay.enabled = true;
    }

    public void InvalidOverlay() {

        invalidOverlay.enabled = true;
    }
}
