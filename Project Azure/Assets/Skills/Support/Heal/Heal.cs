using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class Heal : Skill
{
    
    Damageable target;
    List<int> withinPattern;

     public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {
        
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);

       
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        active = true;
        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Single(x, y);
        });
        
        animator.SetTrigger("Raise Card");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }
        
        Transform slot;

        if (withinPattern[0] >= 0) {

            slot = heroSlotsParam[withinPattern[0]].transform;
            target = playerUnitsParam[withinPattern[0]];
        } else {

            slot = enemySlotsParam[(withinPattern[0] * (-1) - 1)].transform;
            target = enemyUnitsParam[(withinPattern[0] * (-1) - 1)];
        }

        GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
        flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);

        Debug.Log(flair);
    }

    protected override void on_flair_end(string name) {
        
        if (!active) {

            return;
        }

        target.TakeDamage((int)(dataParam.scalings[0] * getTarget(charSlotParam).GetCreation() * (-1f)));
        
        active = false;

        skillFinished.Invoke();
    }

    public override bool CheckDesirable(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        if (getTarget(origin, playerUnits, enemyUnits).InHealthRange(0f, 0.75f)) {

            return check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots);
        }

        return false;
    }

}
