using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

public class Bleed : StatusEffect
{

    // Does damage based on destruction of character who applied effect
    public float damageScaling;

    void Start()
    {

        base.Start();

        turns = 2;
        numberElement.text = turns.ToString();
    }

    public override void DoFinishedFlairStuff()
    {

        int damage = (int)(((float)scaling) * damageScaling);

        if (damage == 0) damage = 1;

        owner.TakeDamage(damage);
        turns--;

        numberElement.text = turns.ToString();

        if (turns == 0)
        {

            statusEffectHolder.FinishEffect(description.name);
        }
    }
}
