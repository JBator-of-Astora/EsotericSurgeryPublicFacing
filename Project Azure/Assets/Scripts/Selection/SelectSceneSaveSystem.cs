using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ItemTypes;
using Sets;
using Rarities;

public class SelectSceneSaveSystem : MonoBehaviour
{

    public CharacterScroll characterScroll;
    public ItemScroll itemScroll;
    public CharacterPane characterPane;

    void Start() {

        load_scene();
    }   

    private void load_scene() {
        
        List<GameObject> itemObjects = ItemLoader.LoadItemOptions();
        List<ItemOption> items = new List<ItemOption>();

        for (int i = 0; i < itemObjects.Count; i++) {

            GameObject temp = Instantiate(itemObjects[i]);
            temp.transform.SetParent(itemScroll.transform, true);

            items.Add(temp.GetComponent<ItemOption>());
            items[i].index = i;
        }

        List<CharacterOption> units = new List<CharacterOption>();

        (List<GameObject>, List<CharacterPersistentData>) tempSplitter = CharacterLoader.GetCharacterOptionsUnlocked();
        List<GameObject> characterObjects = tempSplitter.Item1;
        List<CharacterPersistentData> persistentDataArchive = tempSplitter.Item2;

        for (int i = 0; i < characterObjects.Count; i++) {
                 
            GameObject temp = Instantiate(characterObjects[i]);
            temp.transform.SetParent(characterScroll.transform, true);
            
            units.Add(temp.GetComponent<CharacterOption>());
            
            units[i].Setup();
            units[i].index = i;
            units[i].playerCharacter = temp.GetComponent<PlayerCharacter>();
            units[i].playerCharacter.persistentData = persistentDataArchive[i];

            CharacterPersistentData character = units[i].playerCharacter.persistentData;

            for (int j = 0; j < character.items.Count; j++) {
                
                ItemData item = character.items[j];
                
                if (item != null && item.name != null) {
                    
                    GameObject tempItem = Instantiate(Resources.Load<GameObject>(item.name));
                    tempItem.transform.SetParent(itemScroll.transform, true);

                    items.Add(tempItem.GetComponent<ItemOption>());

                    items[items.Count - 1].GetComponent<ItemOption>().Setup(item);
                    items[items.Count - 1].index = items.Count - 1;
                    items[items.Count - 1].holderIndex = i;

                    switch (j) {

                        case 0:
                            units[i].helmetIndex = items.Count - 1;
                            break;
                        case 1:
                            units[i].chestplateIndex = items.Count - 1;
                            break;
                        case 2:
                            units[i].gauntletsIndex = items.Count - 1;
                            break;
                        case 3:
                            units[i].greavesIndex = items.Count - 1;
                            break;
                        case 4:
                            units[i].weaponIndex = items.Count - 1;
                            break;
                        case 5:
                            units[i].accessoryIndex = items.Count - 1;
                            break;
                    }
                }
            }
        }

        characterScroll.SetUnits(units);
        itemScroll.SetItems(items);
    }

    public void SaveScene() {

        if (characterPane.GetCurrent() != null) {

            characterPane.SetItems();
        }

        List<CharacterOption> units = characterScroll.GetUnits();
        List<ItemOption> items = itemScroll.GetItems();

        List<CharacterPersistentData> unitsToSave = new List<CharacterPersistentData>();
        
        // Items attached to characters will not be saved here
        List<ItemData> itemsToSave = new List<ItemData>();
        
        for (int i = 0; i < units.Count; i++) {

            units[i].SetItems(itemScroll);
            unitsToSave.Add(units[i].playerCharacter.persistentData);
        }

        CharacterLoader.SaveCharacters(unitsToSave);

        for (int i = 0; i < items.Count; i++) {

            if (items[i].holderIndex != -1) {

                itemsToSave.Add(items[i].data);
            } 
        }

        ItemLoader.SaveItems(itemsToSave);
    }
}
