using UnityEngine;
using Bloom;
using System.Collections.Generic;

public class Lunge : Skill
{
    public float flatScaling;

    public override bool Activate(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, Animator animator) {
        
        BattleController.changeSlots?.Invoke(BloomPatternTranslator.GetCoordinateTransformation(charSlot, 0, 1), charSlot);

       return StandardActivateEnemy(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots, animator, "Lunge");
    }

    protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        int flatDamage = (int) ((float) enemyUnitsParam[charSlotParam * (-1) - 1].GetDestruction() * flatScaling);

        Insanity insanity = (Insanity) enemyUnitsParam[charSlotParam * (-1) - 1].GetStatusEffect("Insanity");

        float insanityScaling;

        if (insanity == null) {

            insanityScaling = 0;
        } else {

            insanityScaling = insanity.CalculateScaling();
        }

        flatDamage += (int)((float) flatDamage * insanityScaling);

        Damageable target = playerUnitsParam[withinPattern[0]];
        
        target.TakeDamage(flatDamage);
        target.ApplyEffect("Bleed", enemyUnitsParam[charSlotParam * (-1) - 1].GetDestruction());

        active = false;

        skillFinished?.Invoke();
    }
}
