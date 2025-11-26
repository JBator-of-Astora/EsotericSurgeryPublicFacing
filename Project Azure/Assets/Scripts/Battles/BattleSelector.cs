using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

public class BattleSelector : MonoBehaviour
{
    
    public static event Action exitedSelection;
    public Button exitButton;

    public GameObject ui;
    public GameObject buttonObject;

    public List<BattleOption> options;

    void Start()
    {
        
        exitButton.onClick.AddListener(exit_button_pushed);
        Region.regionSelected += setup_region_selections;
    }

    private void exit_button_pushed() {

        ui.SetActive(false);
        buttonObject.SetActive(false);

        exitedSelection?.Invoke();
    }

    private void setup_region_selections(List<Battle> battles) {

        ui.SetActive(true);
        buttonObject.SetActive(true);

        for (int i = 0; i < options.Count; i++) {

            options[i].SetupDisplay(battles[i]);
        }
    }
}
