using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{

    public Image midgroundBar;
    public Image foregroundBar;
    
    public void ChangeHealthFill(int current, int max) {

        foregroundBar.fillAmount = (float) current / (float) max;
    }

    void Update() {

        if (foregroundBar.fillAmount < midgroundBar.fillAmount) {

            midgroundBar.fillAmount -= Time.deltaTime * 0.5f;
        } else {

            midgroundBar.fillAmount = foregroundBar.fillAmount;
        }
    }
}
