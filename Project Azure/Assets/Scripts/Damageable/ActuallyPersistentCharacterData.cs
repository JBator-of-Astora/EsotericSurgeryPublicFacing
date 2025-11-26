using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ActuallyPersistentCharacterData
{

    public List<ItemData> items;
    public List<string> skillNames;
    public string name;

    public ActuallyPersistentCharacterData(List<ItemData> items, List<string> skillNames, string name) {

        this.items = items;
        this.skillNames = skillNames;
        this.name = name;
    } 
}
