using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Rarities;
using Sets;
using ItemTypes;
using StatTypes;
using UnityEngine.UIElements;

[System.Serializable]
public class ItemData
{
    // Generic Class. Item prefab with subclassed script will handle main stat and set bonuses.
    public string name;
    public int level;

    public ItemType type;
    public Set set;
    public Rarity rarity;

    // 8 Character string that uniquely identifies an item
    public string serialNumber;

    public Stat mainStat;

    const int NUM_SUBSTATS = 3;

    public ItemData(string name, int level, ItemType type, Set set, Rarity rarity, string serialNumber) {

        this.name = name;
        this.level = level;
        
        this.type = type;
        this.set = set;
        this.rarity = rarity;

        this.serialNumber = serialNumber;
        
        set_mainstat();
    }

    /*
        Item types and what mainstats they can have.

        CPU
            Health 
            Defense
            Dodge
        
        CoolingSystem
           Health

        Arms
            Destruction
            Creation
            Crit Chance
        
        Engine
            Health
            Defense 
            Dodge
            
        Legs
            Destruction
            Creation
            Crit Chance

        APG
            Health
            Destruction
            Creation
            Defense
            Crit Chance
            Speed 
            Dodge
    */

    public void SetStatText(Label label)
    {

        mainStat.SetStatText(label);
    }

    // TODO added new stat so need to work on this
    private void set_mainstat()
    {

        int choice = Random.Range(0, 3);

        switch (type)
        {

            case ItemType.CPU:
                {

                    if (choice == 0) mainStat = new Stat(StatCalculator.CalculateHealthMainstat(level), StatType.Health);

                    else if (choice == 1) mainStat = new Stat(StatCalculator.CalculateDefenseMainstat(level), StatType.Defense);

                    else if (choice == 2) mainStat = new Stat(StatCalculator.CalculateDodgeMainstat(level), StatType.Dodge);

                    break;
                }
            case ItemType.CoolingSystem:
                {

                    mainStat = new Stat(StatCalculator.CalculateHealthMainstat(0), StatType.Health);

                    break;
                }
            case ItemType.Arms:
                {

                    if (choice == 0) mainStat = new Stat(StatCalculator.CalculateDestructionMainstat(0), StatType.Destruction);

                    else if (choice == 1) mainStat = new Stat(StatCalculator.CalculateCreationMainstat(level), StatType.Creation);

                    else if (choice == 2) mainStat = new Stat(StatCalculator.CalculateCritChanceMainstat(level), StatType.CriticalChance);

                    break;
                }
            case ItemType.Engine:
                {

                    if (choice == 0) mainStat = new Stat(StatCalculator.CalculateHealthMainstat(level), StatType.Health);

                    else if (choice == 1) mainStat = new Stat(StatCalculator.CalculateDefenseMainstat(level), StatType.Defense);

                    else if (choice == 2) mainStat = new Stat(StatCalculator.CalculateDodgeMainstat(level), StatType.Dodge);

                    break;
                }
            case ItemType.Legs:
                {

                    if (choice == 0) mainStat = new Stat(StatCalculator.CalculateDestructionMainstat(0), StatType.Destruction);

                    else if (choice == 1) mainStat = new Stat(StatCalculator.CalculateCreationMainstat(level), StatType.Creation);

                    else if (choice == 2) mainStat = new Stat(StatCalculator.CalculateCritChanceMainstat(level), StatType.CriticalChance);

                    break;
                }
            case ItemType.APG:
                {

                    choice = Random.Range(0, 7);

                    if (choice == 0) mainStat = new Stat(StatCalculator.CalculateHealthMainstat(level), StatType.Health);

                    else if (choice == 1) mainStat = new Stat(StatCalculator.CalculateDefenseMainstat(level), StatType.Defense);

                    else if (choice == 2) mainStat = new Stat(StatCalculator.CalculateDodgeMainstat(level), StatType.Dodge);

                    else if (choice == 3) mainStat = new Stat(StatCalculator.CalculateDestructionMainstat(0), StatType.Destruction);

                    else if (choice == 4) mainStat = new Stat(StatCalculator.CalculateCreationMainstat(level), StatType.Creation);

                    else if (choice == 5) mainStat = new Stat(StatCalculator.CalculateCritChanceMainstat(level), StatType.CriticalChance);

                    else if (choice == 6) mainStat = new Stat(StatCalculator.CalculateSpeedMainstat(level), StatType.Speed);

                    break;
                }
        }
    }
    
    public Sprite GetSprite() {

        return Resources.Load<Sprite>(name);
    }
}
