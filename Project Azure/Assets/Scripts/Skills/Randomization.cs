using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Randomization
{
    public static bool Roll(int chance) {

        int roll = Random.Range(0, 101);
       
        if (roll <= chance) {

            return true;
        }

        return false;
    }
}
