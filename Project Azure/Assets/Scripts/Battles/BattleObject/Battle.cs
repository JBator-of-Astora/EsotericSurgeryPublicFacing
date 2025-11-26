using UnityEngine;
using System.Collections.Generic;
using Modifiers;

[System.Serializable]
public class Battle
{

    public List<Encounter> encounters;
    public List<ModifierName> modifiers;
    public List<Reward> minorRewards;
    public Reward mainReward;

    public Battle(List<Encounter> encounters, List<ModifierName> modifiers)
    {

        this.encounters = encounters;
        this.modifiers = modifiers;
    }

    public Battle(List<Encounter> encounters, List<ModifierName> modifiers, List<Reward> minorRewards, Reward mainReward)
    {

        this.encounters = encounters;
        this.modifiers = modifiers;
        this.minorRewards = minorRewards;
        this.mainReward = mainReward;
    }

    public PersistentBattle TransformIntoPersistentBattle()
    {

        return new PersistentBattle(this);
    }

    public int GetNumEncounters()
    {

        return encounters.Count;
    }

    public void GiveRewards(CurrencyContainer currencyContainer)
    {

        for (int i = 0; i < minorRewards.Count; i++)
        {

            minorRewards[i].GiveReward(currencyContainer);
        }

        mainReward.GiveReward(currencyContainer);
    }
}
