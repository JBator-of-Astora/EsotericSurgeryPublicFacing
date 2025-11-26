using UnityEngine;

public class WindsOfMana : StatusEffect
{
    public int energyAmount;

    public override void DoFinishedFlairStuff()
    {

        owner.ChangeEnergy(energyAmount);
    }
}
