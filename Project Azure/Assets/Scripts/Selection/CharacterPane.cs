using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using ItemTypes;

public class CharacterPane : MonoBehaviour
{

    public ItemScroll itemScroll;
    public CharacterScroll characterScroll;

    public TextMeshProUGUI nameElement;
    public Image characterIcon;

    // Stats
    public TextMeshProUGUI health;
    public TextMeshProUGUI defense;
    public TextMeshProUGUI dodge;
    public TextMeshProUGUI attack;
    public TextMeshProUGUI critChance;
    public TextMeshProUGUI critDamage;
    public TextMeshProUGUI speed;
    public TextMeshProUGUI accuracy;

    // Need some code for holding data for tooltips
    public Image helmet;
    public Image chestplate;
    public Image gauntlets;
    public Image greaves;
    public Image weapon;
    public Image accessory;

    private CharacterOption current;

    void Start() {

        CharacterOption.characterSelected += character_selected;
        // ItemOption.itemSelected += item_selected;
    }

    public CharacterOption GetCurrent() {

        return current;
    }

    public int GetCurrentIndex() {

        if (current == null) {

            return -1;
        }

        return current.index;
    }

    public PlayerCharacter GetCurrentPlayerCharacter() {

        if (current == null) {

            return null;
        }

        return current.playerCharacter;
    }

    public Sprite GetCurrentIcon() {

        return characterIcon.sprite;
    }

    private void character_selected(CharacterOption selected, Sprite icon) {
        
        current = selected;
        PlayerCharacter character = selected.playerCharacter;

        nameElement.text = character.name;
        characterIcon.sprite = icon;

        set_stats();
        set_icons(selected);
    }

    private void set_icons(CharacterOption selected) {

        helmet.sprite = itemScroll.GetIcon(selected.helmetIndex);
        chestplate.sprite = itemScroll.GetIcon(selected.chestplateIndex);
        gauntlets.sprite = itemScroll.GetIcon(selected.gauntletsIndex);

        greaves.sprite = itemScroll.GetIcon(selected.greavesIndex);
        weapon.sprite = itemScroll.GetIcon(selected.weaponIndex);
        accessory.sprite = itemScroll.GetIcon(selected.accessoryIndex);
    }

    // Sets all current items in player character. We do this lazily ie, only when we need to get character data
    // and at end of scene to save which items are equipped to each character
    public void SetItems() {

        current.SetItems(itemScroll);
    } 

    private void set_stats() {

        PlayerCharacter character = current.playerCharacter;
        SetItems();

        health.text = character.GetMaxHealth().ToString();
        defense.text = character.GetDefense().ToString();
        dodge.text = character.GetDefense().ToString();

        attack.text = character.GetAttack().ToString();

        // The "n2" argument just means that it goes to two decimal places. 
        // It should not be possible to go past two decimal points regardless, but floating point numbers are weird on computers
        critChance.text = ((float) character.GetCritChance() / 100f).ToString("n2") + "%";

        speed.text = character.GetSpeed().ToString();
    }

    /*
    private void item_selected(Sprite icon, int index)
    {

        if (current != null)
        {

            int prevHolder = itemScroll.SetSelected(index, current.index);

            switch (itemScroll.GetType(index))
            {

                case ItemType.Helmet:

                    if (current.helmetIndex != -1)
                    {

                        itemScroll.SetUnselected(current.helmetIndex);
                    }

                    current.helmetIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipHelmet(prevHolder);
                    }

                    helmet.sprite = icon;

                    break;

                case ItemType.Chestplate:

                    if (current.chestplateIndex != -1)
                    {

                        itemScroll.SetUnselected(current.chestplateIndex);
                    }

                    current.chestplateIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipChestplate(prevHolder);
                    }

                    chestplate.sprite = icon;

                    break;

                case ItemType.Gauntlets:

                    if (current.gauntletsIndex != -1)
                    {

                        itemScroll.SetUnselected(current.gauntletsIndex);
                    }

                    current.gauntletsIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipGauntlets(prevHolder);
                    }

                    gauntlets.sprite = icon;

                    break;

                case ItemType.Greaves:

                    if (current.greavesIndex != -1)
                    {

                        itemScroll.SetUnselected(current.greavesIndex);
                    }

                    current.greavesIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipGreaves(prevHolder);
                    }

                    greaves.sprite = icon;

                    break;

                case ItemType.Weapon:

                    if (current.weaponIndex != -1)
                    {

                        itemScroll.SetUnselected(current.weaponIndex);
                    }

                    current.weaponIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipWeapon(prevHolder);
                    }

                    weapon.sprite = icon;

                    break;

                case ItemType.Accessory:

                    if (current.accessoryIndex != -1)
                    {

                        itemScroll.SetUnselected(current.accessoryIndex);
                    }

                    current.accessoryIndex = index;

                    if (prevHolder != -1)
                    {

                        characterScroll.UnequipAccessory(prevHolder);
                    }

                    accessory.sprite = icon;

                    break;
            }

            set_stats();
        }
    }
    */
}
