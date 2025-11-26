using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class Worship : Skill
{

    List<int> withinPattern;    
    Damageable target;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Single(x, y);
        });

        animator.SetTrigger("Flair");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        Transform slot = enemySlotsParam[(withinPattern[0] * (-1)) - 1].transform;
        target = enemyUnitsParam[((withinPattern[0] * (-1)) - 1)];

        GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot); 
        flair.transform.position = new Vector3(slot.position.x - 5, slot.position.y + 10, 0);
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        active = false;
        target.ChangeEnergy(dataParam.buffValue);
        skillFinished?.Invoke();
    }
}
