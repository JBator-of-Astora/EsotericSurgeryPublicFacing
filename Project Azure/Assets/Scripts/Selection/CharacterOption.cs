using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class CharacterOption : MonoBehaviour
{

    private RectTransform rectTransform;
    public GameObject hoverBackground;
    public GameObject selectBackground;
    public PlayerCharacter playerCharacter;
    public Image icon;

    // Equipment Indexes
    public int helmetIndex;
    public int chestplateIndex;
    public int gauntletsIndex;
    public int greavesIndex;
    public int weaponIndex;
    public int accessoryIndex;

    public int index;

    private bool blocked;
    private bool selected;

    private bool characterMode;

    public static event Action<CharacterOption, Sprite> characterSelected;

    public void Setup() {

        rectTransform = GetComponent<RectTransform>();
        SelectButton.uiBlock += ui_block;

        selected = false;

        characterSelected += character_selected;

        characterMode = false;

        SelectButton.changeMode += change_mode;

        // -1 will represent that no item is equipped in that slot
        helmetIndex = -1;
        chestplateIndex = -1;
        gauntletsIndex = -1;
        greavesIndex = -1;
        weaponIndex = -1;
        accessoryIndex = -1;

    }

    void Update()
    {
        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained && !blocked) {

            hoverBackground.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Mouse0) && characterMode) {

                selected = true;
                characterSelected?.Invoke(this, icon.sprite);
            }

        } else {

            hoverBackground.SetActive(false);
        }

        blocked = false;
    }

    public void SetItems(ItemScroll itemScroll) {

        List<ItemData> items = new List<ItemData>();

        items.Add(itemScroll.GetItemData(helmetIndex));
        items.Add(itemScroll.GetItemData(chestplateIndex));
        items.Add(itemScroll.GetItemData(gauntletsIndex));
        
        items.Add(itemScroll.GetItemData(greavesIndex));
        items.Add(itemScroll.GetItemData(weaponIndex));
        items.Add(itemScroll.GetItemData(accessoryIndex));

        playerCharacter.EquipItems(items);
    }

    private void character_selected(CharacterOption character, Sprite icon) {

        if (selected) {
            
            selectBackground.SetActive(true);
            selected = false;
        } else {

            selectBackground.SetActive(false);
        }
    }

    private void ui_block() {

        blocked = true;
        hoverBackground.SetActive(false);
    }

    private void change_mode(bool inMode) {

        characterMode = inMode;
    }
}
