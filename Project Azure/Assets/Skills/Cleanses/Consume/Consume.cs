using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StatusTypes;
using Bloom;

public class Consume : Skill
{

    // Percent max health healed per debuff consumed
    private float healthPercentage = 0.05f;
    // Energy gained per debuff turn consumed
    private int energyGain = 15;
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
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        
        List<StatusEffect> statusEffects = target.GetStatusEffects();

        int turnsCleansed = 0;

        for (int i = 0; i < statusEffects.Count; i++) {

            if (statusEffects[i].HasType(StatusType.DamageOverTime)) {

                turnsCleansed += statusEffects[i].GetTurns();
            }
        }

        target.Cleanse();

        Damageable caster = playerUnitsParam[charSlotParam];
        caster.TakeDamage((-1) * (int)((float) turnsCleansed * healthPercentage * (float) caster.GetMaxHealth()));
        caster.ChangeEnergy(energyGain * turnsCleansed);

        active = false;
        skillFinished?.Invoke();
    }

    protected override bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

         if (origin >= 0) {

            if (playerUnits[origin].IsDead()) {

                return false;
            }

            if (playerUnits[origin].GetStatusEffects().Count == 0) {

                return false;
            }
        } else {

            if (enemyUnits[(origin * (-1)) - 1].IsDead()) {

                return false;
            }

            if (enemyUnits[(origin * (-1)) - 1].GetStatusEffects().Count == 0) {

                return false;
            }
        }

        return true;
    }
}
