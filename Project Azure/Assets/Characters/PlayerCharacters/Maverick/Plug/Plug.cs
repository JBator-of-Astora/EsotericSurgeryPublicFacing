using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class Plug : Skill
{
    
    List<int> withinPattern;

    // Variables just used for this skill
    private int power;
    private int relationshipStatus;
    Damageable target;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        active = true;

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Single(x, y);
        });

        animator.SetTrigger("Plug");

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
            target = enemyUnitsParam[((withinPattern[0] * (-1)) - 1)];
        }

        relationshipStatus = playerUnitsParam[charSlotParam].GetRelationshipStatus();

        power = playerUnitsParam[charSlotParam].GetInfluence() * 20 + 20;

        GameObject flair;

        if (relationshipStatus == 1 || relationshipStatus == 0) {

            flair = GameObject.Instantiate(dataParam.flairs[0], slot);
        } else {

            flair = GameObject.Instantiate(dataParam.flairs[1], slot);
            power = power * (-1);
        }

        flair.transform.position = new Vector3(slot.position.x - 5, slot.position.y + 10, 0);
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        active = false;
        target.ChangeEnergy(power);
        skillFinished?.Invoke();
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
}
