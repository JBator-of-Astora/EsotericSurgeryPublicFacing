using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class FeedDelusions : Skill
{

    List<int> withinPattern;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        active = true;

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.DoubleColumn(x, y);
        });

        playerUnits[charSlot].ChangeEnergy(-20);

        animator.SetTrigger("FeedDelusion");

        return true;
    }

    protected override bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {
        
        if (playerUnits[charSlot].GetCurrentEnergy() < 20) {

            return false;
        }

        (int, int) originCoord = BloomPatternTranslator.coordinate_translation(origin);

        // Cannot be cast on back row or first row of hero party
        if (originCoord.Item2 == -3 || originCoord.Item2 == 0) {

            return false;
        }

        return true;
    }

     protected override void on_animation_event(int id) {

        if (!active) {

            return;
        }

        // There will always be an even amount of slots
        int j = withinPattern.Count - 1;
        
        // The get_within_pattern method adds to list starting from bottom right to the top left
        for (int i = 0; i < j; i++) {
            
            int slot1;
            int slot2;
            bool doSwap = false;
            
            if (withinPattern[j] >= 0) {

                slot1 = playerUnitsParam[withinPattern[j]].slot;

                if (playerUnitsParam[withinPattern[j]].HasEffect("Fear")) {

                    doSwap = true;
                }

            } else {
                
                slot1 = enemyUnitsParam[withinPattern[j] * (-1) - 1].slot;
                if (enemyUnitsParam[withinPattern[j] * (-1) - 1].HasEffect("Fear")) {

                    doSwap = true;
                }
            }

            if (withinPattern[i] >= 0) {

                slot2 = playerUnitsParam[withinPattern[i]].slot;
            } else {

                slot2 = enemyUnitsParam[withinPattern[i] * (-1) - 1].slot;
            }

            if (doSwap) {
                
                Debug.Log("Slot 1: " + slot1 + " Slot 2: " + slot2);
                BattleController.changeSlots?.Invoke(slot1, slot2);
            }
            j--;
        }

        skillFinished?.Invoke();
    }

}
