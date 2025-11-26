using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnSpeedComparer : IComparer<Damageable>
{

    public int Compare(Damageable x, Damageable y) {

        return x.turnSpeed.CompareTo(y.turnSpeed);
    }
}
