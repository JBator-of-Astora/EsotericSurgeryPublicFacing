using UnityEngine;

public class Sleepless : Enemy
{

    void Start()
    {

        base.Awake();
        ApplyEffect("DeterioratingState");
    }
}
