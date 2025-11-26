using System.Collections;
using System.Collections.Generic;
using ItemTypes;
using UnityEngine;
using System;

[System.Serializable]
public class CharacterPersistentData
{

    /*
        0: CPU
        1: CoolingSystem
        2: Arms
        3: Engine
        4: Legs
        5: APG
    */

    public List<ItemData> items;
    public List<SkillData> skills;

    public string name;

    public static event Action<string> itemRemoved;
    public static event Action<string, string, int> skillAdded;

    public CharacterPersistentData(string nameP)
    {

        name = nameP;

        skills = new List<SkillData>();
        items = new List<ItemData>();

        setup_skills();
        setup_items();

        skillAdded += skill_added;
    }

    private void setup_skills()
    {

        skills = new List<SkillData>();

        for (int i = 0; i < 4; i++)
        {

            skills.Add(null);
        }
    }

    private void setup_items()
    {

        items = new List<ItemData>();

        for (int i = 0; i < 6; i++)
        {

            items.Add(null);
        }
    }

    public CharacterPersistentData(string nameP, List<ItemData> itemsP)
    {

        name = nameP;
        items = itemsP;

        skillAdded += skill_added;
    }

    public CharacterPersistentData(string name, List<ItemData> items, List<SkillData> skills)
    {

        this.name = name;
        this.items = items;
        this.skills = skills;

        skillAdded += skill_added;
    }

    public void SetItems(List<ItemData> itemsP)
    {

        items = itemsP;
    }

    public void AddSkill(SkillData data, int slotNum)
    {

        if (skills == null || skills.Count == 0)
        {

            setup_skills();
        }

        skills[slotNum] = data;
        skillAdded?.Invoke(name, data.skillName, slotNum);
    }

    public void RemoveSkill(SkillData data)
    {

        if (skills == null || skills.Count == 0)
        {

            setup_skills();
        }

        for (int i = 0; i < 4; i++)
        {

            if (skills[i] == null)
            {

                continue;
            }

            if (skills[i].name == data.name)
            {

                skills[i] = null;
                return;
            }
        }
    }

    public void RemoveItem(ItemData itemData)
    {

        if (items == null || items.Count == 0)
        {

            setup_items();
        }

        for (int i = 0; i < 6; i++)
        {

            if (items[i] == null)
            {

                continue;
            }

            if (items[i].serialNumber == itemData.serialNumber)
            {

                itemRemoved?.Invoke(items[i].serialNumber);
                items[i] = null;
            }
        }
    }

    // Returns serial number
    public void AddItem(ItemData item)
    {

        if (items == null || items.Count == 0)
        {

            setup_items();
        }

        switch (item.type)
        {

            case ItemType.CPU:

                itemRemoved?.Invoke(items[0].serialNumber);
                items[0] = item;

                return;

            case ItemType.CoolingSystem:

                itemRemoved?.Invoke(items[1].serialNumber);
                items[1] = item;

                return;

            case ItemType.Arms:

                itemRemoved?.Invoke(items[2].serialNumber);
                items[2] = item;

                return;

            case ItemType.Engine:

                itemRemoved?.Invoke(items[3].serialNumber);
                items[3] = item;

                return;

            case ItemType.Legs:

                itemRemoved?.Invoke(items[4].serialNumber);
                items[4] = item;

                return;

            case ItemType.APG:

                itemRemoved?.Invoke(items[5].serialNumber);
                items[5] = item;

                return;
        }

        Debug.LogError("Item with type not handled passed to persistent character data");
    }

    public List<Sprite> GetSprites()
    {

        if (items == null || items.Count == 0)
        {

            setup_items();
        }

        List<Sprite> sprites = new List<Sprite>();

        for (int i = 0; i < items.Count; i++)
        {

            if (items[i] != null)
            {

                sprites.Add(items[i].GetSprite());
            }
            else
            {

                sprites.Add(null);
            }
        }

        return sprites;
    }

    public List<SkillData> GetSkills()
    {

        if (skills == null || skills.Count == 0)
        {

            setup_skills();
        }

        return skills;
    }

    public List<ItemData> GetItems()
    {

        if (items == null || items.Count == 0)
        {

            setup_items();
        }

        return items;
    }

    public ActuallyPersistentCharacterData CreatePersistentData()
    {

        if (skills == null || skills.Count == 0)
        {

            setup_skills();
        }

        List<string> names = new List<string>();

        for (int i = 0; i < skills.Count; i++)
        {

            if (skills[i] == null)
            {

                names.Add("Slash");
            }
            else
            {

                names.Add(skills[i].skillName);
            }
        }

        return new ActuallyPersistentCharacterData(items, names, name);
    }

    private void skill_added(string name, string skillName, int slotNum)
    {

        if (skills == null || skills.Count == 0)
        {

            setup_skills();
        }

        if (name == this.name)
        {

            for (int i = 0; i < skills.Count; i++)
            {

                if (skills[i] == null) continue;

                if (skillName == skills[i].skillName && slotNum != i)
                {

                    skills[i] = null;
                    return;
                }
            }
        }
        else
        {

            for (int i = 0; i < skills.Count; i++)
            {

                if (skills[i] == null) continue;

                if (skillName == skills[i].skillName)
                {

                    skills[i] = null;
                    return;
                }
            }
        }
    }

    public bool CheckHasItem(ItemData item)
    {

        if (items == null || items.Count == 0)
        {

            setup_items();
        }

        foreach (ItemData equippedItem in items)
        {

            if (equippedItem == null) continue;

            if (equippedItem.serialNumber == item.serialNumber)
            {

                return true;
            }
        }

        return false;
    }
}