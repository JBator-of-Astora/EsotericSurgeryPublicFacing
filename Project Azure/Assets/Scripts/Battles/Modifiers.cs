using System.ComponentModel;
using System.Runtime.Versioning;
using UnityEngine;

namespace Modifiers {

    [System.Serializable]
    public enum ModifierName {
        WindsOfMana,
    }

    public static class ModifierSetter
    {

        // Bosses and enemy types are special cases
        public static void SetModifier(ModifierName name, Damageable[] playerUnits, Damageable[] enemyUnits)
        {

            switch (name)
            {

                case ModifierName.WindsOfMana:
                    WindsOfMana(playerUnits, enemyUnits);
                    break;

            }
        }

        public static Description GetDescription(ModifierName name)
        {

            return Resources.Load<Description>(GetModifierAsString(name)); 
        }

        public static string GetModifierAsString(ModifierName name)
        {

            switch (name)
            {

                case ModifierName.WindsOfMana:
                    return "Winds of Mana";
            }

            return "";
        }

        public static void WindsOfMana(Damageable[] playerUnits, Damageable[] enemyUnits)
        {

            for (int i = 0; i < playerUnits.Length; i++)
            {

                playerUnits[i].ApplyEffect("GustsOfMana");
                enemyUnits[i].ApplyEffect("GustsOfMana");
            }
        }

    }
}
