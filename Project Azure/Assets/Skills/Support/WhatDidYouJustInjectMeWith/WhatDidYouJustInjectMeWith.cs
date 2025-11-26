using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class WhatDidYouJustInjectMeWith : Skill
{
    List<int> withinPattern;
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

        animator.SetTrigger("Raise Card");

        return true;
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

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        Transform slot;

        if (withinPattern[0] >= 0) {

            target = playerUnitsParam[withinPattern[0]];
            slot = heroSlotsParam[withinPattern[0]].transform;
        } else {

            target = enemyUnitsParam[(withinPattern[0] * (-1)) - 1];
            slot = enemySlotsParam[(withinPattern[0] * (-1)) - 1].transform;
        }

        GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
        flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        target.ApplyEffect("Fear");

        int healingAmount = playerUnitsParam[charSlotParam].GetMaxHealth() / 10;
        target.TakeDamage((-1) * healingAmount);

        active = false;
        skillFinished?.Invoke();
    }
}
