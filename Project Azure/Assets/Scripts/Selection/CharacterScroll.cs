using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rarities;
public class CharacterScroll : MonoBehaviour
{
    List<CharacterOption> units;

    void Start()
    {
        /*
        units = new List<CharacterOption>();
        List<GameObject> characters = CharacterLoader.GetCharacterOptionsUnlocked();

        for (int i = 0; i < characters.Count; i++) {

            GameObject temp = Instantiate(characters[i]);
            temp.transform.SetParent(transform, true);

            units.Add(temp.GetComponent<CharacterOption>());
            units[i].index = i;
        }
        */
    }

    public void SetUnits(List<CharacterOption> unitOptions) {

        units = unitOptions;
    }

    // Should only be used for saving scene
    public List<CharacterOption> GetUnits() {

        return units;
    }

    public void UnequipHelmet(int index) {

        units[index].helmetIndex = -1;
    }

    public void UnequipChestplate(int index) {

        units[index].chestplateIndex = -1;
    }

    public void UnequipGauntlets(int index) {

        units[index].gauntletsIndex = -1;
    }

    public void UnequipGreaves(int index) {

        units[index].greavesIndex = -1;
    }

    public void UnequipWeapon(int index) {

        units[index].weaponIndex = -1;
    }

    public void UnequipAccessory(int index) {

        units[index].accessoryIndex = -1;
    }
}
