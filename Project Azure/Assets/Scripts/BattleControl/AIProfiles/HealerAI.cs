using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
// Will prioritize healing over damage most of the time.
public class HealerAI : BattelAIProfileTemplate 
{
    public override List<Decision> GetDecisions(Skill chosenSkill, List<List<Damageable>> damageableCombinations)
    {
        List<Decision> decisions = new List<Decision>();
        foreach(List<Damageable> combination in damageableCombinations){
            Decision decision = new Decision(chosenSkill, combination);
            decisions.Add(decision);
        }

        return decisions;
    }

    public override int ChooseSkill(List<Skill> skills)
    {
        // Generating probability distribution.

        int[] frequency = new int[4];
        int[] priority = new int[4];
        double number;
        Random random = new Random();

        foreach(Skill skill in skills){
            if(skill.getSkillData().types.Contains(SkillTypes.SkillType.Healing)){
                priority[skills.IndexOf(skill)] = 1;
            }
            else{
                priority[skills.IndexOf(skill)] = 0;
            }
        }

        for (int ctr = 0; ctr <=99; ctr++){
            number = random.NextDouble();
            int index = (int) Math.Floor(number*4);
            if (priority[index] == 1){
                frequency[index] +=2;
            }else{
                frequency[index] ++;
            }

            
        }

        // Using distribution to choose skill.
        int sum = frequency.Sum();
        double[] normalizedFrequency = new double[4];
        
        for(int i = 0; i < 4; i++){
            normalizedFrequency[i] =  ((double)(frequency[i])) / sum;
        }
        double choice = random.NextDouble();
        double range = normalizedFrequency[0];
        if (range > choice){
            return 0;
        }
        else if ((normalizedFrequency[1] + range) > choice){
            return 1;
        }
        else if ((normalizedFrequency[2] + normalizedFrequency[1] + range) > choice){
            return 2;
        }
        else{
            return 3;
        }
    }
}