using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StatTypes;
using Sets;

public class PlayerCharacter : Damageable
{

    public CharacterPersistentData persistentData;

    private Damageable[] playerUnits;
    private Damageable[] enemyUnits;

    List<ItemSet> itemSets;

    public void Start()
    {

        base.Awake();
        persistentData = new CharacterPersistentData(name);
    }

    public void SetPersistentData(ActuallyPersistentCharacterData persistentData, Damageable[] playerUnits, Damageable[] enemyUnits)
    {

        this.persistentData = setup_skills(persistentData);
        this.playerUnits = playerUnits;
        this.enemyUnits = enemyUnits;

        itemSets = ItemSet.GetSets(this, playerUnits, enemyUnits);

        apply_items();
    }

    private CharacterPersistentData setup_skills(ActuallyPersistentCharacterData characterData)
    {

        skills = new List<Skill>();
        List<SkillData> data = new List<SkillData>();

        for (int i = 0; i < characterData.skillNames.Count; i++)
        {

            GameObject skill = Resources.Load<GameObject>(characterData.skillNames[i]);
            skills.Add(skill.GetComponent<Skill>());

            data.Add(skills[i].dataParam);
        }

        return new CharacterPersistentData(name, characterData.items, data);
    }

    // Apply percentage stats first, then base stats
    private void apply_items()
    {

        int healthPercentAdd = 0;
        int defensePercentAdd = 0;
        int destructionPercentAdd = 0;
        int creationPercentAdd = 0;

        // Done because we don't want to apply items multiple times
        setup_stats();

        itemSets = ItemSet.GetSets(this, null, null);

        for (int i = 0; i < itemSets.Count; i++)
        {

            itemSets[i].AfterBaseStatsSetup();
        }

        for (int i = 0; i < persistentData.items.Count; i++)
        {

            // If no item is equipped in slot, it is nulled
            if (persistentData.items[i] == null)
            {

                continue;
            }

            // Dirty but works

            Stat mainStat = persistentData.items[i].mainStat;

            switch (mainStat.type)
            {

                case StatType.Health:
                    maxHealth += mainStat.value;
                    break;
                case StatType.Defense:
                    defense += mainStat.value;
                    break;
                case StatType.Dodge:
                    dodge += mainStat.value;
                    break;
                case StatType.Destruction:
                    destruction += mainStat.value;
                    break;
                case StatType.Creation:
                    creation += mainStat.value;
                    break;
                case StatType.CriticalChance:
                    crit += mainStat.value;
                    break;
                case StatType.Speed:
                    speed += mainStat.value;
                    break;
            }
        }

        currentHealth = maxHealth;
    }
    // Just an interface to provide some abstraction to getting the data
    // (int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, SkillData data)
    public void HighlightSkill(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, int skillNum)
    {

        skills[skillNum].Highlight(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots);
    }

    // Interface just like function above
    public bool ActivateSkill(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, int skillNum)
    {

        return skills[skillNum].Activate(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
    }

    public int GetSkillActivations(int skillNum)
    {

        return skills[skillNum].dataParam.activations;
    }

    public virtual bool SkillOneConditions()
    {

        return true;
    }

    public virtual bool SkillTwoConditions()
    {

        return true;
    }

    public virtual bool SkillThreeConditions()
    {

        return true;
    }

    public virtual bool SkillFourConditions()
    {

        return true;
    }

    public void EquipSkill(SkillData data, int slotNum)
    {

        persistentData.AddSkill(data, slotNum);
    }

    public void UnEquipSkill(SkillData data)
    {

        persistentData.RemoveSkill(data);
    }

    public void EquipItems(List<ItemData> items)
    {

        persistentData.SetItems(items);
        apply_items();
    }

    public void EquipItem(ItemData item)
    {

        persistentData.AddItem(item);
        apply_items();
    }

    public void UnEquipItem(ItemData item)
    {

        persistentData.RemoveItem(item);
        apply_items();
    }

    public List<Sprite> GetItemSprites()
    {

        return persistentData.GetSprites();
    }

    public List<ItemData> GetItemData()
    {

        return persistentData.GetItems();
    }

    public List<SkillData> GetSkills()
    {

        return persistentData.GetSkills();
    }

    public SkillData GetSkillAtIndex(int index)
    {

        return persistentData.GetSkills()[index];
    }

    public bool CheckHasItem(ItemData item)
    {

        return persistentData.CheckHasItem(item);
    }
}
