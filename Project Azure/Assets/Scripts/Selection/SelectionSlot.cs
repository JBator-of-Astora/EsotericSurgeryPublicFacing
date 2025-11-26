using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SelectionSlot : MonoBehaviour
{

    public bool selected;
    public RectTransform rectTransform;
    public GameObject hoverObject;
    public int slotNum;

    public static event Action<int> slotClicked;

    void Start()
    {
        
        selected = false;
        rectTransform = GetComponent<RectTransform>();

        slotClicked += slot_clicked;
    }

    private void slot_clicked(int slotNumber) {

        if (slotNumber != slotNum) {

            selected = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
     
        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            hoverObject.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Mouse0)) {

                selected = true;
                slotClicked?.Invoke(slotNum);
            }

        } else if (!selected) {

            hoverObject.SetActive(false);
        }
    }
}
