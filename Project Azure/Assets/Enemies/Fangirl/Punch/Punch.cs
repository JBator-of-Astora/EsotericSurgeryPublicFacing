using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class Punch : Skill
{
    
    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        active = true;
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);

        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Single(x,y);
        });

        animator.SetTrigger("Punch");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        Transform slot;

        if (withinPattern[withinPattern.Count - 1] >= 0) {

            slot = heroSlotsParam[withinPattern[withinPattern.Count - 1]].transform;
        } else {

            slot = enemySlotsParam[(withinPattern[withinPattern.Count - 1] * (-1)) - 1].transform;
        }

        GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
        flair.transform.position = new Vector3(slot.position.x - 5, slot.position.y + 40, 0);
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        int damage = enemyUnitsParam[charSlotParam * (-1) - 1].GetAttack() * dataParam.damageValue / 100;

        playerUnitsParam[withinPattern[withinPattern.Count - 1]].TakeDamage(damage);

        active = false;
        skillFinished?.Invoke();
    }
}
