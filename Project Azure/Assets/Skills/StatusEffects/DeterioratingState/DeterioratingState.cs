using UnityEngine;

public class DeterioratingState : StatusEffect
{

    public override void DoFinishedFlairStuff()
    {

        owner.ApplyEffect("Insanity");
    }
}
