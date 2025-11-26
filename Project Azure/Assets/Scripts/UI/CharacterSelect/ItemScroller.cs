using UnityEngine;
using System.Collections.Generic;
using ItemTypes;
using Sets;
using Rarities;

public class ItemScroller : MonoBehaviour
{
    
    private List<CharacterSelectItem> items;
    
    void Start() {

        ItemCreator creator = new ItemCreator();

        List<GameObject> tempItems = ItemLoader.LoadItemOptions();
        List<ItemData> itemData = ItemLoader.LoadItems();

        items = new List<CharacterSelectItem>();

        for (int i = 0; i < tempItems.Count; i++) {

            GameObject temp = Instantiate(tempItems[i]);
            temp.transform.SetParent(transform, true);
            temp.transform.localScale = new Vector3(1, 1, 1);

            items.Add(temp.GetComponent<CharacterSelectItem>());
            items[i].Setup(itemData[i]);
        }
    }
}
