using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burning : StatusEffect
{

    // What the fuck
    void Start()
    {

        base.Awake();
    }

    public override void DoFinishedFlairStuff()
    {
        
        int damage = (int)(((float)owner.GetMaxHealth()) * 0.05f);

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
