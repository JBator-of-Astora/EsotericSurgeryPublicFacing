using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class Diss : Skill
{
    
    int maxFlairs;
    int flairs;
    List<int> withinPattern;
    List<Damageable> targets;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        active = true;

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.ThreeRow(x, y);
        });

        playerUnits[charSlot].ChangeEnergy(-100);
        animator.SetTrigger("Diss");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        maxFlairs = withinPattern.Count;
        flairs = 0;

        targets = new List<Damageable>();

        for (int i = 0; i < withinPattern.Count; i++) {
            Transform slot;

            if (withinPattern[i] >= 0) {

                targets.Add(playerUnitsParam[withinPattern[i]]);
                slot = heroSlotsParam[withinPattern[i]].transform;
            } else {

                targets.Add(enemyUnitsParam[(withinPattern[i] * (-1)) - 1]);
                slot = enemySlotsParam[(withinPattern[i] * (-1)) - 1].transform;
            }

            GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
            flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
        }
    }

    protected override bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        if (playerUnits[charSlot].GetCurrentEnergy() < 100) {

            return false;
        }

        return true;
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        int relationshipStatus = playerUnitsParam[charSlotParam].GetRelationshipStatus();
        int damage = (int) ((float) (playerUnitsParam[charSlotParam].GetInfluence() * playerUnitsParam[charSlotParam].GetAttack()) * 0.3f);

        Debug.Log(damage);

        if (relationshipStatus == 0 || relationshipStatus == 1) {

            damage = damage * (-1);
        }

        targets[flairs].TakeDamage(damage);

        flairs++;

        if (flairs == maxFlairs) {

            active = false;
            skillFinished?.Invoke();
        }
    }
}