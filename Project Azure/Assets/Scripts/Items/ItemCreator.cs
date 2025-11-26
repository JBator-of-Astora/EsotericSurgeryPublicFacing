using UnityEngine;
using ItemTypes;
using Sets;
using Rarities;
using System.Collections.Generic;

// Only Designed for one of these to exist per scene.
// Other updates to item pool will not be reflected here potentially making
// inconsistent states
public class ItemCreator
{
    
    private static int serialNumberLength = 8;
    private List<ItemData> items;

    public ItemCreator()
    {

        items = ItemLoader.LoadItems();

        if (items == null)
        {

            items = new List<ItemData>();
        }
    }

    public ItemData GenerateItem(string name, int level, ItemType type, Set set, Rarity rarity) {

        string serialNumber = "";

        do {

            serialNumber = generate_serial_number();
        } while (!check_new_serial(serialNumber));

        items.Add(new ItemData(name, level, type, set, rarity, serialNumber));
        ItemLoader.SaveItems(items);

        return items[items.Count - 1];
    }

    public ItemData GenerateItem(ItemData item)
    {

        string serialNumber = "";

        do
        {

            serialNumber = generate_serial_number();
        } while (!check_new_serial(serialNumber));

        item.serialNumber = serialNumber;

        items.Add(item);
        ItemLoader.SaveItems(items);

        return items[items.Count - 1];
    }

    private bool check_new_serial(string serialNumber)
    {

        for (int i = 0; i < items.Count; i++)
        {

            if (items[i].serialNumber == serialNumber)
            {

                return false;
            }
        }

        return true;
    }

    private string generate_serial_number() {

        string serialNumber = "";

        for (int i = 0; i < serialNumberLength; i++) {

            int index = Random.Range(0, 36);

            // This is because ints and letters are a different part of the table
            if (index <= 9) {

                index = index + 48;
            } else {

                index = index + 55;
            }

            serialNumber += (char) index;
        }

        return serialNumber;
    }
}