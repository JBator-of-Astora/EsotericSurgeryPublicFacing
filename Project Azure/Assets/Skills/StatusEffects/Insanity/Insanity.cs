using UnityEngine;

public class Insanity : StatusEffect
{

    public float damageBuffPerToken = 0.05f;

    void Start()
    {

        turns = 1;
        numberElement.text = turns.ToString();
    }

    public float CalculateScaling()
    {

        return GetTurns() * damageBuffPerToken;
    }

    public override void Reapply()
    {

        turns += 1;
        numberElement.text = turns.ToString();
    }
}
