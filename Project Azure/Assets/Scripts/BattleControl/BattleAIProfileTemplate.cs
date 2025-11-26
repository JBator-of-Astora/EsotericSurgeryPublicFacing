using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Bloom;

public class BattelAIProfileTemplate : MonoBehaviour
{

    // Calculates priority list of enemy characters to damage.
    public virtual List<int> CalculateDamagePriority(List<Damageable> playerUnits){

        List<int> threatValues = new List<int>();

        foreach(Damageable playerUnit in playerUnits){
            // Priority function goes here. Currently priority = attack + (max_health - current_health) (THIS IS A PLACEHOLDER)
            threatValues.Add(playerUnit.GetAttack() + (playerUnit.GetMaxHealth() - playerUnit.GetCurrentHealth()));
        }

        List<int> damagePriority = new List<int>();
        List<int> sortedThreat = new List<int>(threatValues);

        sortedThreat.Sort();

        foreach(int threatValue in sortedThreat){
            int threatIndex = threatValues.IndexOf(threatValue);

            if(damagePriority.Contains(threatIndex)){
                threatValues.Remove(threatValue);
                threatIndex = threatValues.IndexOf(threatValue);
            }

            damagePriority.Add(threatIndex);

        }

        return damagePriority;
    }

    // Calculates priority list of which allied characters to heal.
    public virtual List<int> CalculateHealingPriority(List<Damageable> enemyUnits){

        List<int> healingPriority = new List<int>();
        List<int> missingHealth = new List<int>();

        foreach(Damageable enemyUnit in enemyUnits){
            // Priority function goes here. Currently priority = MaxHealth - CurrentHealth.
            missingHealth.Add(enemyUnit.GetMaxHealth() - enemyUnit.GetCurrentHealth());
        }

        List<int> missingHealthSorted = new List<int>(missingHealth);
        missingHealthSorted.Sort();

        foreach(int health in missingHealth){
            int healthIndex = missingHealthSorted.IndexOf(health);

            if(healingPriority.Contains(healthIndex)){
                missingHealthSorted.Remove(healthIndex);
            } 

            healingPriority.Add(healthIndex);
        }

        return healingPriority;
    }

    // Returns which skill the AI will use. Default is to choose a random skill. Defined with probability distribution in AI profiles.
    public virtual int ChooseSkill(List<Skill> skills){
        return Random.Range(0,skills.Count);
    }

    // Gets all combinations of targets using get_within_pattern WIP.
    private List<List<Damageable>> getCombinations(Skill chosenSkill, List<Damageable> enemyUnits, List<Damageable> playerUnits){
        List<List<Damageable>> allTargets = new List<List<Damageable>>();
        for( int i = -9; i < 9; i++){
            List<Damageable> targets = new List<Damageable>();
            SkillData data = chosenSkill.getSkillData();
            List<int> withinPattern = new List<int>();
            int origin = i;

            // Generating first list of slots. Enumerates each slot from -9 to 8 assuming enemy slots are -9 to -1 and player slots are 0 to 8.
            switch (data.pattern) {
                case BloomPattern.Cross:
                        withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                            return BloomPatternTranslator.Cross(x, y);
                        });
                    break;
                case BloomPattern.BottomLeftSquare:
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.BottomLeftSquare(x, y);
                    });
                    break;
                case BloomPattern.Column:
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.Column(x, y);
                    });
                    break;
                case BloomPattern.DoubleColumn:
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.DoubleColumn(x, y);
                    });
                    break;
                case BloomPattern.Single: 
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.Single(x, y);
                    });
                    break;
                case BloomPattern.SmallCone:
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.SmallCone(x, y);
                    });
                    break;
                case BloomPattern.ThreeRow:
                    withinPattern = chosenSkill.get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.ThreeRow(x,y);
                    });
                    break;
                default: 
                    withinPattern = new List<int>();
                    break;
            }
            List<Damageable> damageablesAtOrigin = new List<Damageable>();
            foreach(int slot in withinPattern){
                if(slot>-1){
                    damageablesAtOrigin.Add(playerUnits[slot]);
                }
                else{
                    damageablesAtOrigin.Add(enemyUnits[(slot)*(-1)]);
                }
                
            }
            allTargets.Add(damageablesAtOrigin);
        }
        return allTargets;
    }

    // Will be defined per AI profile. Get's all decisions from chosen skill.
    public virtual List<Decision> GetDecisions(Skill chosenSkill, List<List<Damageable>> damageableCombinations){
        return null;
    }

    /*  
        Default is to select the decision with maximum value.
        Call this method to get a Decision object with the list of targets, a chosen skill. 
        Get Combinations method still WIP. Needs to convert get within pattern index list into damageable list.
    */
    public virtual Decision MakeDecision(List<Skill> skills, List<Damageable> enemyUnits, List<Damageable> playerUnits){
        int chosenSkill = ChooseSkill(skills);
        List<Decision> decisions = GetDecisions(skills[chosenSkill],getCombinations(skills[chosenSkill], enemyUnits, playerUnits));
        List<int> values = new List<int>();
        foreach(Decision decision in decisions){
            values.Add(decision.GetValue());
        }
        return decisions[values.IndexOf(values.Max())];
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
