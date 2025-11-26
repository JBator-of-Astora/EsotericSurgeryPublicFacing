using UnityEngine;
using Modifiers;
using System.Collections.Generic;

// Saveable version of Battle
[System.Serializable]
public class PersistentBattle
{

    public List<string> encounterNames;
    public List<ModifierName> modifiers;
    public List<string> rewardNames;
    public string mainRewardName;

    public PersistentBattle(List<string> encounterNames, List<ModifierName> modifiers)
    {

        this.encounterNames = encounterNames;
        this.modifiers = modifiers;
    }

    public PersistentBattle(Battle battle)
    {

        this.encounterNames = get_encounter_names(battle.encounters);
        this.modifiers = battle.modifiers;
        this.rewardNames = get_reward_names(battle.minorRewards);
        this.mainRewardName = battle.mainReward.name;
    }

    private List<string> get_encounter_names(List<Encounter> encounters)
    {

        List<string> encounterNames = new List<string>();

        foreach (Encounter encounter in encounters)
        {

            encounterNames.Add(encounter.name);
        }

        return encounterNames;
    }

    private List<string> get_reward_names(List<Reward> rewards)
    {

        List<string> rewardNames = new List<string>();

        foreach (Reward reward in rewards)
        {

            rewardNames.Add(reward.name);
        }

        return rewardNames;
    }

    public Battle TransformIntoBattle()
    {

        List<Encounter> encounters = new List<Encounter>();

        for (int i = 0; i < encounterNames.Count; i++)
        {

            GameObject temp = Resources.Load<GameObject>(encounterNames[i]);

            encounters.Add(temp.GetComponent<Encounter>());
        }

        return new Battle(encounters, modifiers, get_rewards(), get_reward(mainRewardName));
    }

    private List<Reward> get_rewards()
    {

        List<Reward> rewards = new List<Reward>();

        for (int i = 0; i < rewardNames.Count; i++)
        {

            rewards.Add(get_reward(rewardNames[i]));
        }

        return rewards;
    }

    private Reward get_reward(string name)
    {

        return Resources.Load<Reward>(name);
    }
}
