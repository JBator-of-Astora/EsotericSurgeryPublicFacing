using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;
using System;
using SkillTypes;
using TargettingTypes;

public class Skill : MonoBehaviour
{   
    // Called when skill is finished
    public static Action skillFinished;
    /*
        Animations will play before activating the skill
        These params are held here while animation play
        int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, SkillData data
    */

    // To stop non-active skill from reacting to events
    public bool active = false;

    protected int originParam;
    protected int charSlotParam;
    protected Damageable[] playerUnitsParam;
    protected Damageable[] enemyUnitsParam;
    protected List<Slot> heroSlotsParam;
    protected List<Slot> enemySlotsParam;
    protected Animator animatorParam;

    // Cannot find where other one is being changed
    protected List<Slot> newHeroSlotParam;

    public SkillData dataParam;
    // End of held params

    protected  List<int> withinPattern;

    protected void set_params(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {

        originParam = origin;
        charSlotParam = charSlot;
        playerUnitsParam = playerUnits;
        enemyUnitsParam = enemyUnits;
        heroSlotsParam = heroSlots;
        enemySlotsParam = enemySlots;
        animatorParam = animator;
    }
        
    public Skill(){   

        SkillFlair.endFlair += on_flair_end;
        AnimationEvents.animationEvent += on_animation_event;
    }

    // This is used for doing certain things once a flair is over
    protected virtual void on_flair_end(string name) {
        if (active) {

            skillFinished?.Invoke();
        }
    }

    // Int can be passed from animation events. Optional, can just pass zero if it is not needed
    protected virtual void on_animation_event(int id) {

        if (!active) {

            return;
        }

        for (int i = 0; i < withinPattern.Count; i++) {

            Transform slot = getSlot(withinPattern[i]);

            GameObject flair = GameObject.Instantiate(dataParam.flairs[0], slot);
            flair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
        }
    }

    public delegate bool BloomTranslator(int origin, int target);

    // (int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, SkillData data)
    public virtual void Highlight(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {
        
        List<int> withinPattern;
        
        switch (dataParam.pattern) {
            case BloomPattern.Cross:
                    withinPattern = get_within_pattern(origin, (int x, int y) => {
                        return BloomPatternTranslator.Cross(x, y);
                    });
                break;
            case BloomPattern.BottomLeftSquare:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.BottomLeftSquare(x, y);
                });
                break;
            case BloomPattern.Column:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.Column(x, y);
                });
                break;
            case BloomPattern.DoubleColumn:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.DoubleColumn(x, y);
                });
                break;
            case BloomPattern.Single: 
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.Single(x, y);
                });
                break;
            case BloomPattern.SmallCone:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.SmallCone(x, y);
                });
                break;
            case BloomPattern.ThreeRow:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.ThreeRow(x,y);
                });
                break;
            case BloomPattern.All:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.All(x,y);
                });
                break;
            case BloomPattern.Enemies:
                withinPattern = get_within_pattern(origin, (int x, int y) => {
                    return BloomPatternTranslator.Enemies(x,y);
                }); 
                break;
            default: 
                withinPattern = new List<int>();
                break;
        }

        if (!check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) && additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            for (int i = 0; i < withinPattern.Count; i++) {
                
                if (withinPattern[i] >= 0) {

                    heroSlots[withinPattern[i]].ValidOverlay();
                } else {

                    enemySlots[((withinPattern[i] * (-1)) - 1)].ValidOverlay();
                }
            }
        } else {

            for (int i = 0; i < withinPattern.Count; i++) {

                if (withinPattern[i] >= 0) {

                    heroSlots[withinPattern[i]].InvalidOverlay();
                } else {

                    enemySlots[(withinPattern[i] * (-1)) - 1].InvalidOverlay();
                }
            }
        }
    }

    // Checks if meets conditions then starts animation. Events will trigger unique events in each skill class that control the skill
    public virtual bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {
        skillFinished?.Invoke();
        return true;
    }

    // One Used by battle controller. Newest version
    public virtual bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {
        skillFinished?.Invoke();
        return true;
    }

    // Normal Activate. To Reduce boilerplate code. Most standard activations will call this

    public bool StandardActivate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator, string animationName) {

       
        active = true;
        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);
     
        if (check_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots) || !additional_conditions(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots)) {
            
            return false;
        } 
        
        withinPattern = get_within_pattern(origin, GetBloomTranslator());

        animator.SetTrigger(animationName);
        
        return true;
    }

    public bool StandardActivateEnemy(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator, string animationName) {

        active = true;

       

        set_params(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator);

        withinPattern = get_within_pattern(origin, GetBloomTranslator());

        animator.SetTrigger(animationName);

        return true;
    }


    // For enemy AI. Returns true if this is a target that it makes sense to use on. i.e. not healing an enemy or attacking an ally
    public virtual bool CheckDesirable(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        return TargettingTypeOracle.IsDesirable(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, dataParam.targettingType);
    }

    // Returns true if the skill does not satisfy all conditions
    protected virtual bool check_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

        Damageable user = getTarget(charSlot, playerUnits, enemyUnits);

        if (dataParam.HasType(SkillType.AliveRequired) && getTarget(origin, playerUnits, enemyUnits).IsDead()) {

            return true;
        }

        if (user.statusEffectHolder.HasEffect("Fear") && dataParam.HasType(SkillType.Attack)) {

            return true;
        }

        if (charSlot >= 0) {

            if (!BloomPatternTranslator.IsValidTarget(origin, charSlot, dataParam)) {

            return true;
            }
        } else {

            if (!BloomPatternTranslator.IsValidTargetEnemyVersion(origin, charSlot, dataParam)) {

                return true;
            }
        }

        return false;
    }

    // Additional skill specifc conditions that a skill might have for going off
    protected virtual bool additional_conditions(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {
        
        return true;
    }

    public BloomTranslator GetBloomTranslator() {

        switch (dataParam.pattern) {

            case BloomPattern.Cross:
                return (int x, int y) => {

                    return BloomPatternTranslator.Cross(x,y);
                };

            case BloomPattern.BottomLeftSquare:
                return (int x, int y) => {

                    return BloomPatternTranslator.BottomLeftSquare(x, y);
                };

            case BloomPattern.Column:
                return (int x, int y) => {

                    return BloomPatternTranslator.Column(x, y);
                };

            case BloomPattern.DoubleColumn:
                return (int x, int y) => {

                    return BloomPatternTranslator.Column(x, y);
                };

            case BloomPattern.Single:
                return (int x, int y) => {

                    return BloomPatternTranslator.Single(x, y);
                };

            case BloomPattern.SmallCone:
                return (int x, int y) => {

                    return BloomPatternTranslator.SmallCone(x, y);
                };

            case BloomPattern.ThreeRow:
                return (int x, int y) => {

                    return BloomPatternTranslator.ThreeRow(x, y);
                };

            case BloomPattern.All:
                return (int x, int y) => {

                    return BloomPatternTranslator.All(x, y);
                };  

            case BloomPattern.Enemies:
                return (int x, int y) => {

                    return BloomPatternTranslator.Enemies(x, y);
                }; 
        }

        return (int x, int y) => {

            return BloomPatternTranslator.Cross(x,y);
        };
    }

    // Keep it going this way, because some skills rely on there being a certain ordering
    public virtual List<int> get_within_pattern(int origin, BloomTranslator translator) {

        List<int> withinPattern = new List<int>();

        for (int i = -4; i < 4; i++) {

            if (translator(origin, i)) {

                withinPattern.Add(i);
            }
        }

        return withinPattern;
    }

    public SkillData getSkillData(){
        return dataParam;
    }

    public string GetName() {

        return dataParam.skillName;
    }

    protected Damageable getTarget(int num) {

        if (num >= 0) {

            return playerUnitsParam[num];
        }

        return enemyUnitsParam[(num * (-1) - 1)];
    }

    protected Damageable getTarget(int num, Damageable[] playerUnits, Damageable[] enemyUnits) {

        if (num >= 0) {

            return playerUnits[num];
        }

        return enemyUnits[(num * (-1) - 1)];
    }

    protected Transform getSlot(int num) {

        if (num >= 0) {

            return heroSlotsParam[num].transform;
        }

        return enemySlotsParam[num].transform;
    }
}