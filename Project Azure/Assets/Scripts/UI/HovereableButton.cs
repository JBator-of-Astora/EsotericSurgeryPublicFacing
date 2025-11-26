using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HovereableButton : MonoBehaviour
{
    public GameObject hovered;
    private RectTransform rectTransform;

    // Start is called before the first frame update
    public void Start()
    {

        rectTransform = GetComponent<RectTransform>();    
    }

    public void Update()
    {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            hovered.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Mouse0)) {

                ButtonPressed();
            }
        } else {

            hovered.SetActive(false);
        }
    }

    public virtual void ButtonPressed() {}
}
