using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using StatTypes;
using System;
using UnityEngine.UI;

public class ItemOption : MonoBehaviour
{

    // Basically used as a temporary id
    public int index;
    public int holderIndex;

    public ItemData data;

    private RectTransform rectTransform;
    public GameObject border;
    public GameObject selectedBorder;

    public Image icon;

    public TextMeshProUGUI mainStatElement;
    public List<TextMeshProUGUI> substatElements;

    private bool blocked;
    private bool characterMode;

    public static event Action<Sprite, int> itemSelected;

    void Start() {

        rectTransform = GetComponent<RectTransform>();
        SelectButton.uiBlock += ui_block;

        characterMode = false;

        SelectButton.changeMode += change_mode;

        holderIndex = -1;
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained && !blocked) {
            
            border.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Mouse0) && !characterMode) {
                
                // Character pane with set the highlight if the item can be equipped
                itemSelected?.Invoke(icon.sprite, index);
            }

        } else {
            
            border.SetActive(false);
        }

        blocked = false;
    }

    public void Setup(ItemData itemData) {

        data = itemData;

        /*
        for (int i = 0; i < itemData.substats.Count; i++) {

            set_stat_text(itemData.substats[i], substatElements[i]);
        }
        */

        set_stat_text(itemData.mainStat, mainStatElement);
    }

    private void set_stat_text(Stat stat, TextMeshProUGUI uiElement) {
        
        switch (stat.type) {

            case StatType.Health:
                uiElement.text = "Health: " + stat.value;
                break;
            
            case StatType.Defense:
                uiElement.text = "Defense: " + stat.value;
                break;
            
            case StatType.Dodge:
                uiElement.text = "Dodge: " + stat.value;
                break;

            case StatType.Destruction:
                uiElement.text = "Destruction: " + stat.value;
                break;

            case StatType.Creation:
                uiElement.text = "Creation: " + stat.value;
                break;

            case StatType.CriticalChance:
                uiElement.text = "Crit Chance: " + ((float) stat.value / 100f).ToString("n2") + "%";
                break;

            case StatType.Speed:
                uiElement.text = "Speed: " + stat.value;
                break;
        }
        
    }

    private void ui_block() {

        blocked = true;
        border.SetActive(false);
    }

    private void change_mode(bool inMode) {

        characterMode = inMode;
    }
}
