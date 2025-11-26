using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using StatTypes;

public class CharacterSelectItem : MonoBehaviour
{
    
    public ItemData data;
    private RectTransform rectTransform;
    
    public Image icon;
    
    public TextMeshProUGUI name;
    public TextMeshProUGUI mainStat;

    public static event Action<ItemData> itemSelected;

    void Start() {

        rectTransform = GetComponent<RectTransform>();
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            if (Input.GetKeyDown(KeyCode.Mouse0)) {

                itemSelected?.Invoke(data);
            }
        }
    }

    public void Setup(ItemData data) {

        this.data = data;
        icon.sprite = data.GetSprite();
        name.text = data.name;

        set_stat_text();
    }

     private void set_stat_text() {
        
        Stat stat = data.mainStat;

        switch (stat.type) {

            case StatType.Health:
                mainStat.text = "Health: " + stat.value;
                break;
            
            case StatType.Defense:
                mainStat.text = "Defense: " + stat.value;
                break;
            
            case StatType.Dodge:
                mainStat.text = "Dodge: " + stat.value;
                break;

            case StatType.Destruction:
                mainStat.text = "Destruction: " + stat.value;
                break;

            case StatType.Creation:
                mainStat.text = "Creation " + stat.value;
                break;

            case StatType.CriticalChance:
                mainStat.text = "Crit Chance: " + ((float) stat.value / 100f).ToString("n2") + "%";
                break;

            case StatType.Speed:
                mainStat.text = "Speed: " + stat.value;
                break;
        }
        
    }
}
