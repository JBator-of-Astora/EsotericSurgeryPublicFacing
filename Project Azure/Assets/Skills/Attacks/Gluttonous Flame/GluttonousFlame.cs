using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class GluttonousFlame : Skill
{
    List<int> withinPattern;
    List<Damageable> targets;
    int flairs;
    int damage;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        // Flairs is used to avoid potention synchronization problems/race conditions on on_flair_end
        flairs = 0;
        active = true;
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);

        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.BottomLeftSquare(x, y);
        });

        animator.SetTrigger("Raise Card");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        damage = playerUnitsParam[charSlotParam].GetAttack() * 5;

        targets = new List<Damageable>();

        for (int i = 0; i < withinPattern.Count; i++) {

            Transform slot;

            if (withinPattern[i] >= 0) {

                slot = heroSlotsParam[withinPattern[i]].transform;
                targets.Add(playerUnitsParam[withinPattern[i]]);
            } else {

                slot = enemySlotsParam[(withinPattern[i] * (-1) - 1)].transform;
                targets.Add(enemyUnitsParam[(withinPattern[i] * (-1) - 1)]);
            }

            GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
            flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
        }
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        targets[flairs].TakeDamage(damage);
        targets[flairs].ApplyEffect("Burning");

        flairs++;

        if (flairs == withinPattern.Count) {

            active = false;
            skillFinished.Invoke();
        }
    }
}
