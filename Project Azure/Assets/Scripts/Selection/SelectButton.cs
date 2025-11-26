using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SelectButton : MonoBehaviour
{
    public GameObject sprite;
    public GameObject spriteInverted;
    public GameObject text;
    public GameObject textInverted;

    private RectTransform rectTransform;

    public static event Action uiBlock;

    // Button Used for toggling panes. Following are panes that are toggled
    public GameObject onPane;
    public GameObject offPane;

    // True for character mode. False for item mode
    public bool modeSet;

    public static event Action<bool> changeMode;

    void Start() {

        rectTransform = GetComponent<RectTransform>();
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            spriteInverted.SetActive(true);
            textInverted.SetActive(true);

            sprite.SetActive(false);
            text.SetActive(false);

            uiBlock?.Invoke();

            if (Input.GetKeyDown(KeyCode.Mouse0)) {

                onPane.SetActive(true);
                offPane.SetActive(false);

                changeMode?.Invoke(modeSet);
            }
        } else {

            sprite.SetActive(true);
            text.SetActive(true);

            spriteInverted.SetActive(false);
            textInverted.SetActive(false);
        }
    }
}
