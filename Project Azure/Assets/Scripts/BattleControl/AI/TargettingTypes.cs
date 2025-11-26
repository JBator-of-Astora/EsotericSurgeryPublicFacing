using Bloom;
using System.Collections.Generic;
using UnityEngine;

namespace TargettingTypes
{

    public enum TargettingType {
        EarliestMelee,
    }

    public static class TargettingTypeOracle {

        public static bool IsDesirable(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots, TargettingType type) {

            switch (type) {

                case TargettingType.EarliestMelee:
                    return earliest_melee(origin, charSlot, playerUnits, enemyUnits, heroSlots, enemySlots);
            }

            return true;
        }

        // If character is alive in first column, can only target first column. Otherwise can target second column
        // Target must also be alive
        private static bool earliest_melee(int origin, int charSlot, Damageable[] playerUnits, Damageable[] enemyUnits, List<Slot> heroSlots, List<Slot> enemySlots) {

            if (origin < 0) {

                return false;
            }
            
            if (playerUnits[origin].IsDead()) {

                return false;
            }

            (int, int) coordinate = BloomPatternTranslator.coordinate_translation(origin);

            int row = coordinate.Item1;
            int column = coordinate.Item2;

            if (column == 1 && (!playerUnits[0].IsDead() || !playerUnits[1].IsDead())) {
                
                return false;
            }

            return true;
        }
    }
}
