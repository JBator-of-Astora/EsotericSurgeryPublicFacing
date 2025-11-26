using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ItemTypes;
using Sets;
using Rarities;

public class ItemScroll : MonoBehaviour
{
    private List<ItemOption> items;

    // Lot of optimization can be done here like setting indexes first or not making a new list
    // I am not sure this is needed with the speed of modern processors and the item limit in the game
    void Start() {
        /*
        List<ItemData> bemp = new List<ItemData>();
        bemp.Add(new ItemData("Inferior Sickle", 3, ItemType.Weapon, Set.Attack, Rarity.Inferior));
        ItemLoader.SaveItems(bemp);
        */
    
        List<GameObject> tempItems = ItemLoader.LoadItemOptions();

        items = new List<ItemOption>();

        for (int i = 0; i < tempItems.Count; i++) {

            GameObject temp = Instantiate(tempItems[i]);
            temp.transform.SetParent(transform, true);

            items.Add(temp.GetComponent<ItemOption>());
        }
    
    }

    public void SetItems(List<ItemOption> itemOptions) {

        items = itemOptions;
    }

    public List<ItemOption> GetItems() {

        return items;
    }

    public int SetSelected(int index, int holderIndex) {

        int temp = items[index].holderIndex;

        items[index].selectedBorder.SetActive(true);
        items[index].holderIndex = holderIndex;

        return temp;
    }

    public void SetUnselected(int index) {

        items[index].selectedBorder.SetActive(false);
        items[index].holderIndex = -1;
    }

    public ItemType GetType(int index) {

        return items[index].data.type;
    }

    public Sprite GetIcon(int index) {

        if (index == -1) {

            return Resources.Load<Sprite>("ItemPane");
        }

        return items[index].icon.sprite;
    }

    public ItemData GetItemData(int index) {

        if (index == -1) {

            return null;
        }

        return items[index].data;
    }
}
