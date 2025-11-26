using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Random = UnityEngine.Random;

public class EnemyAI : MonoBehaviour
{
    
    public List<Skill> topLeftSlot;
    public List<Skill> topRightSlot;
    public List<Skill> bottomLeftSlot;
    public List<Skill> bottomRightSlot;
    
    private int turnCount = 0;

    public SkillOption MakeChoice(Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot, List<Slot> heroSlots, List<Slot> enemySlots) {

        List<Skill> possibleSkills;

        switch (charSlot) {
            case -1:
                possibleSkills = topLeftSlot;
                break;
            case -2:
                possibleSkills = bottomLeftSlot;
                break;
            case -3:
                possibleSkills = topRightSlot;
                break;
            case -4:
                possibleSkills = bottomRightSlot;
                break;
            default:
                throw new Exception("Invalid char slot given too Enemy AI");
        }

        // Not sure if choosing random on SkillOption rather than on Skill is a good idea, but trying code like this is good for me right now
        List<SkillOption> options = new List<SkillOption>();

        foreach (Skill skill in possibleSkills) {

            options.AddRange(GenerateOptions(skill, playerUnits, enemyUnits, charSlot, heroSlots, enemySlots));    
        }

        if (options.Count == 0) {

            throw new Exception("AI has no possible skills to use");
        }
        
        return options[getRandomInt(0, options.Count - 1)];
    }

    public List<SkillOption> GenerateOptions(Skill skill, Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot, List<Slot> heroSlots, List<Slot> enemySlots) {

        List<SkillOption> options = new List<SkillOption>();

        for (int i = 0; i < 4; i++) {

            if (skill.CheckDesirable(i, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
                
                options.Add(new SkillOption(skill, i));
            }

            if (skill.CheckDesirable(i * (-1) - 1, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {

                options.Add(new SkillOption(skill, i * (-1) - 1));
            }
        }

        return options;
    }

    // These do not need to be used, but gives the option to have AI act differently based on slot
    private SkillOption slot1Decision(Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot) {

        return null;
    }

    private SkillOption slot2Decision(Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot) {

        return null;
    }

    private SkillOption slot3Decision(Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot) {

        return null;
    }

    private SkillOption slot4Decision(Damageable[] playerUnits, Damageable[] enemyUnits, int charSlot) {

        return null;
    }

    private List<int> getTargetsInHealthRange(float min, float max, Damageable[] playerUnits, Damageable[] enemyUnits) {

        List<int> targets = new List<int>();

        for (int i = 0; i < 4; i++) {

            float currentPlayerPercentage = (float) playerUnits[i].GetCurrentHealth() / (float) playerUnits[i].GetMaxHealth();

            if (currentPlayerPercentage >= min && currentPlayerPercentage <= max) {

                targets.Add(i);
            }

            float currentEnemyPercentage = (float) enemyUnits[i].GetCurrentHealth() / enemyUnits[i].GetMaxHealth();

            if (currentEnemyPercentage >= min && currentEnemyPercentage <= max) {

                targets.Add(i * (-1) - 1);
            }
        }

        return targets;
    }

    private int getRandomInt(int min, int max) {

        return Random.Range(min, max + 1);
    }
    
}
