using System.Collections.Generic;
using SkillTypes;
// Wrapper class used to wrap decisions made by the AI and calculate their value.
public class Decision
{
    private const int baseValue = 100;
    private int value;
    private Skill skill;
    private SkillData data;
    private List<Damageable> targets;

    public Decision(Skill decisionSkill, List<Damageable> decisionTargets){
        skill = decisionSkill;
        data = decisionSkill.getSkillData();
        targets = decisionTargets;
        CalculateValue();
    }

    // Calculates the value of the decision
    public void CalculateValue(){
        foreach(SkillType type in data.types){
            switch(type){
                case (SkillTypes.SkillType.Attack):
                    foreach(Damageable target in targets){
                        int alignment = target.slot >=0 ? -1 : 1;
                        value += ((data.damageValue/(target.GetCurrentHealth()+1))*baseValue) * alignment;
                    }
                    break;
                case (SkillTypes.SkillType.Buff):
                    foreach(Damageable target in targets){
                        int alignment = target.slot >=0 ? -1 : 1;
                        value += data.buffValue * alignment;
                    }
                    break;
                case (SkillTypes.SkillType.Debuff):
                    foreach(Damageable target in targets){
                        int alignment = target.slot >=0 ? -1 : 1;
                        value += data.buffValue * alignment;
                    }
                    break;
                case (SkillTypes.SkillType.Healing):
                    foreach(Damageable target in targets){
                        int alignment = target.slot >=0 ? -1 : 1;
                        value += ((data.damageValue/(target.GetMissingHealth()+1))*baseValue) * alignment;
                    }
                    break;
            }
        }

    }

    public int GetValue(){
        return value;
    }

    public List<Damageable> getTargets(){
        return targets;
    }

    public Skill GetSkill(){
        return skill;
    }
    
    public SkillData GetSkillData(){
        return data;
    }
}