using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class SelectionOption : MonoBehaviour
{

    private RectTransform rectTransform;

    public void Start() {

        rectTransform = GetComponent<RectTransform>();
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            //rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 150);
        } else {

            //rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 100);
        }
    }
}
