using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;

public class CrossBlast : Skill
{
    
    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {
        
        List<int> withinPattern = get_within_pattern(origin, (int x, int y) => {

            return BloomPatternTranslator.Cross(x, y);
        });

        int damage = playerUnits[charSlot].GetAttack();

        if (BloomPatternTranslator.IsValidTarget(origin, charSlot, dataParam)) {

            for (int i = 0; i < withinPattern.Count; i++) {

                if (withinPattern[i] >= 0) {
                    
                    playerUnits[withinPattern[i]].TakeDamage(0);
                } else {

                    enemyUnits[(withinPattern[i] * (-1)) - 1].TakeDamage(0);
                }
            }

            return true;
        }

        return false;
    }
}
