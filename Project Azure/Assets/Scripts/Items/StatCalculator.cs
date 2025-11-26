using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StatTypes;

public static class StatCalculator
{   

    // Keep this because might use this if gem system is implemented
    private static int do_stat_rolls(int minimum, int maximum, int level) {

        int amount = 0;

        for (int i = 0; i < level; i++) {

            amount += Random.Range(minimum, maximum + 1);
        }

        return amount;
    }


    // Main stats

    public static int CalculateHealthMainstat(int level) {

        if (level == 5) {

            return (level - 1) * 40 + 50;
        } 

        return level * 40;
    }

    public static int CalculateDestructionMainstat(int level) {

        if (level == 5) {

            return (level - 1) * 15 + 20;
        }

        return level * 15;
    }

    public static int CalculateCreationMainstat(int level) {

        if (level == 5) {

            return (level - 1) * 10 + 20;
        }

        return level * 10;
    }

    public static int CalculateDefenseMainstat(int level) {

        return level * 5;
    }

    public static int CalculateCritChanceMainstat(int level) {

        return level * 200;
    }

    public static int CalculateDodgeMainstat(int level) {

        return level * 3;
    }

    public static int CalculateSpeedMainstat(int level) {

        return level * 4; 
    }
}
