using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Damageable
{


    public EnemyAI ai;

    public bool ActivateSkill(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, int skillNum) {
        
        return skills[skillNum].Activate(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots);
    }

    public void RunTurn(int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        SkillOption choice = ai.MakeChoice(playerUnits, enemyUnits, charSlot, heroSlots, enemySlots);
        
        choice.GetSkill().Activate(choice.GetOrigin(), charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);

    }

    public virtual bool SkillOneConditions() {

        return true;
    }

    public virtual bool SkillTwoConditions() {

        return true;
    }

    public virtual bool SkillThreeConditions() {

        return true;
    }

    public virtual bool SkillFourConditions() {

        return true;
    }
}
