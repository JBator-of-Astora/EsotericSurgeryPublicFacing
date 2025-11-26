using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class ShotgunBlast : Skill
{   

    int flairs;
    List<int> withinPattern;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {
        
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
        
        // Tracks how many flairs have went off. 
        flairs = 0;

       
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 

        active = true;
        withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.SmallCone(x, y);
        });
        
        animator.SetTrigger("Raise Card");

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

        if (flairs == 0) {
            
            int damage = playerUnitsParam[charSlotParam].GetAttack();

            if (withinPattern[withinPattern.Count - 1] >= 0) {

                playerUnitsParam[withinPattern[withinPattern.Count - 1]].TakeDamage(damage);

                if (!playerUnitsParam[withinPattern[withinPattern.Count - 1]].IsDead()) {

                    active = false;
                    skillFinished?.Invoke();
                    return;
                }
            } else {

                enemyUnitsParam[(withinPattern[withinPattern.Count - 1] * (-1)) - 1].TakeDamage(damage);

                if (!enemyUnitsParam[(withinPattern[withinPattern.Count - 1] * (-1)) - 1].IsDead()) {

                    active = false;
                    skillFinished?.Invoke();
                    return;
                }
            }

            flairs++;
            
            for (int i = 0; i < withinPattern.Count - 1; i++) {
                
                Transform slot;

                if (withinPattern[i] >= 0) {

                    slot = heroSlotsParam[withinPattern[i]].transform;
                } else {

                   slot = enemySlotsParam[(withinPattern[i] * (-1)) - 1].transform;
                }

                GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
                flair.transform.position = new Vector3(slot.position.x - 5, slot.position.y + 40, 0);
            

            }
        } else {

            active = false;
            int damage = playerUnitsParam[charSlotParam].GetAttack() / 2;

            for (int i = 0; i < withinPattern.Count - 1; i++) {

                Transform slot;

                if (withinPattern[i] >= 0) {

                    playerUnitsParam[withinPattern[i]].TakeDamage(damage);
                    playerUnitsParam[withinPattern[i]].ApplyEffect("Fear");
                } else {

                    enemyUnitsParam[(withinPattern[i] * (-1)) - 1].TakeDamage(damage);
                    enemyUnitsParam[(withinPattern[i] * (-1)) - 1].ApplyEffect("Fear");
                }
            }

            skillFinished?.Invoke();
        }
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
