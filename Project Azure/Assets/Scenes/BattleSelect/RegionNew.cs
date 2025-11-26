using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections.Generic;
using Modifiers;

[CreateAssetMenu(fileName = "RegionNew", menuName = "Scriptable Objects/RegionNew")]
public class RegionNew : ScriptableObject
{

    public string name;
    public List<Encounter> level1Encounters;
    public List<Encounter> level2Encounters;
    public List<Encounter> level3Encounters;

    public List<Reward> possibleDrops;
    public List<Reward> possibleMissionRewards;

    public List<ModifierName> regionalModifiers;

    public List<Battle> GenerateLevels(int modifierCount, int numBattles)
    {

        List<Battle> battles = new List<Battle>();

        for (int i = 0; i < numBattles; i++)
        {

            battles.Add(GenerateBattle(modifierCount));
        }

        return battles;
    }

    public Battle GenerateBattle(int modifierCount)
    {

        List<Encounter> encounters = get_encounters();
        List<ModifierName> modifiers = get_modifiers(modifierCount);
        List<Reward> minorRewards = get_minor_rewards(3);
        Reward majorReward = possibleMissionRewards[Random.Range(0, possibleMissionRewards.Count)];

        return new Battle(encounters, modifiers, minorRewards, majorReward);
    }

    protected virtual List<Reward> get_minor_rewards(int numRewards) {

        List<Reward> rewards = new List<Reward>();

        for (int i = 0; i < numRewards; i++)
        {

            rewards.Add(possibleDrops[Random.Range(0, possibleDrops.Count)]);
        }

        return rewards;
    }

    protected virtual List<Encounter> get_encounters()
    {

        List<Encounter> encounters = new List<Encounter>();

        encounters.Add(level1Encounters[Random.Range(0, level1Encounters.Count)]);
        encounters.Add(level2Encounters[Random.Range(0, level2Encounters.Count)]);
        encounters.Add(level3Encounters[Random.Range(0, level3Encounters.Count)]);

        return encounters;
    }

    protected virtual List<ModifierName> get_modifiers(int modifierCount) {

        List<ModifierName> modifiers = new List<ModifierName>();

        if (modifierCount >= regionalModifiers.Count)
        {

            modifiers = regionalModifiers;
        }
        else
        {

            for (int i = 0; i < modifierCount; i++)
            {

                ModifierName newModifier;

                do
                {

                    newModifier = regionalModifiers[Random.Range(0, regionalModifiers.Count)];
                } while (modifier_present(newModifier, modifiers));

                modifiers.Add(newModifier);
            }
        }

        return modifiers;
    }

    private bool modifier_present(ModifierName name, List<ModifierName> chosenModifiers) {

        for (int i = 0; i < chosenModifiers.Count; i++)
        {

            if (chosenModifiers[i] == name)
            {

                return true;
            }
        }

        return false;
    }
}
