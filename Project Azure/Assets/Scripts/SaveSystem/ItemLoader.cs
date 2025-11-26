using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class ItemLoader
{
    
    private static string itemBaseName = "ItemOption";

    public static void SaveItems(List<ItemData> archive) {
        
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/archive";
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, archive);
        stream.Close();
    }

    public static List<ItemData> LoadItems() {
        
        string path = Application.persistentDataPath + "/archive";

        if (File.Exists(path)) {

            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            List<ItemData> data = formatter.Deserialize(stream) as List<ItemData>;
            stream.Close();

            return data;
        }

        return null;
    }

    public static List<GameObject> LoadItemOptions() {

        List<ItemData> itemData = LoadItems();

        List<GameObject> itemOptions = new List<GameObject>();

        for (int i = 0; i < itemData.Count; i++) {
            
            // Later Modify this to discriminate based on rarity

            GameObject temp = Resources.Load<GameObject>(itemBaseName);
            itemOptions.Add(temp);
            
            itemOptions[i].GetComponent<CharacterSelectItem>().Setup(itemData[i]);
        }

        return itemOptions;
    }
}
