using UnityEngine;


// Wrapper class for enemy AI indicating possible skill and its target.
public class SkillOption 
{
    
    private Skill skill;
    private int originSlot;

    public SkillOption(Skill skill, int originSlot) {

        this.skill = skill;
        this.originSlot = originSlot;
    }

    public Skill GetSkill() {

        return skill;
    }

    public int GetOrigin() {

        return originSlot;
    }
}
