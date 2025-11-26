using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

// Inherited by collab. Keep this in mind when editing this class
public class Beef : Skill
{

    List<int> withinPattern;
    protected Damageable target;
    
    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        active = true;

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Single(x, y);
        });
        
        animator.SetTrigger("Beef");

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

            slot = enemySlotsParam[(withinPattern[0] * (-1)) - 1].transform;
            target = enemyUnitsParam[(withinPattern[0] * (-1)) - 1];
        }
        
        GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
        flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
    }

    protected override bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

         if (origin >= 0) {

            if (playerUnits[origin].IsDead()) {

                return false;
            }
        } else {

            if (enemyUnits[(origin * (-1)) - 1].IsDead()) {

                return false;
            }
        }

        return true;
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }
        Debug.Log("This is run");
        target.AddRelationship("Beefing", playerUnitsParam[charSlotParam].gameObject.GetInstanceID());
        playerUnitsParam[charSlotParam].AddRelationship("Beefing", target.gameObject.GetInstanceID());

        active = false;
        Debug.Log("Should be disabled");
        skillFinished?.Invoke();
    }
}
