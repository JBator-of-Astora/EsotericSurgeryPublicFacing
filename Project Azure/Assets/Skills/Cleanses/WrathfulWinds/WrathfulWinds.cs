using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class WrathfulWinds : Skill
{
    
    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        List<int> withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Column(x, y);
        });

        if (BloomPatternTranslator.IsValidTarget(origin, charSlot, dataParam)) {

            Damageable caster = playerUnits[charSlot];

            if (caster.GetCurrentEnergy() < 20) {

                return false;
            } else {

                caster.ChangeEnergy(-20);
            }

            for (int i = 0; i < withinPattern.Count; i++) {
                
                int characterSlot = withinPattern[i];
                int behindSlot = BloomPatternTranslator.GetCoordinateTransformation(characterSlot, 0, -1);

                Damageable hitUnit;
                
                if (characterSlot >= 0) {

                    hitUnit = playerUnits[characterSlot];
                } else {

                    hitUnit = enemyUnits[(characterSlot * (-1)) - 1];
                }

                if (behindSlot >= -9) {
                    
                    List<StatusEffect> effects = hitUnit.GetStatusEffects();
                    Damageable behindUnit;

                    if (behindSlot >= 0) {

                        behindUnit = playerUnits[behindSlot];
                    } else {

                        behindUnit = enemyUnits[(behindSlot * (-1)) - 1];
                    }

                    for (int j = 0; j < effects.Count; j++) {
                        
                        behindUnit.ApplyEffect(effects[j].GetName());
                    }
                }
                
                if (Randomization.Roll(50)) {
                    
                    hitUnit.Cleanse();
                }
            }

            return true;
        }
       
       return false;
    }

    int flairs;
    List<int> withinPattern;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {
        
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
       
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        // Tracks how many flairs have went off
        flairs = 0;

        active = true;
        playerUnits[charSlot].ChangeEnergy(-20);

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Column(x, y);
        });
        
        animator.SetTrigger("Raise Card");

        return true;
    }

    protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        for (int i = 0; i < withinPattern.Count; i++) {

            Transform slot;

            if (withinPattern[i] >= 0) {

                slot = heroSlotsParam[withinPattern[i]].transform;
            } else {

                slot = enemySlotsParam[withinPattern[i] * (-1) - 1].transform;
            }

            GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
            flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
        }
    }

    protected override void on_flair_end(string name) {


        if (!active) { 
            
            return;
        }

        int characterSlot = withinPattern[flairs];
        int behindSlot = BloomPatternTranslator.GetCoordinateTransformation(characterSlot, 0, -1);

        Damageable hitUnit;

        if (characterSlot >= 0) {

            hitUnit = playerUnitsParam[characterSlot];
        } else {

            hitUnit = enemyUnitsParam[characterSlot * (-1) - 1];
        }

        if (behindSlot >= - 9) {

            List<StatusEffect> effects = hitUnit.GetStatusEffects();
            Damageable behindUnit;

            if (behindSlot >= 0) {

                behindUnit = playerUnitsParam[behindSlot];
            } else {

                behindUnit = enemyUnitsParam[(behindSlot * (-1)) - 1];
            }

            for (int j = 0; j < effects.Count; j++) {
                        
                behindUnit.ApplyEffect(effects[j].GetName());
            }
        }

        if (Randomization.Roll(50)) {

            hitUnit.Cleanse();
        }

        flairs++;

        if (flairs == withinPattern.Count) {

            active = false;
            skillFinished?.Invoke();
        }
    }

    protected override bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        if (playerUnits[charSlot].GetCurrentEnergy() < 20) {

            return false;
        }

        return true;
    }
}