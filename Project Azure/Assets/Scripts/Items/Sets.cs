using System.Collections.Generic;
using UnityEngine;

namespace Sets {

    public enum Set {
        ProtocolDestroy,
        HammerOfShara,
    }

    public class ItemSet {

        protected PlayerCharacter owner;
        protected Damageable[] playerUnits;
        protected Damageable[] enemyUnits;

        protected Set setName;
        protected int setPieces;

        public static int maxSetCount = 10;

        public static List<ItemSet> GetSets(PlayerCharacter owner, Damageable[] playerUnits, Damageable[] enemyUnits)
        {

            List<ItemSet> sets = new List<ItemSet>();
            List<ItemData> items = owner.GetItemData();

            for (int i = 0; i < items.Count; i++)
            {

                if (items[i] != null)
                {

                    bool setAlreadyMade = false;

                    for (int j = 0; j < sets.Count; j++)
                    {

                        if (sets[j].GetSetName() == items[i].set)
                        {

                            sets[j].UpdateSetPieces();

                            setAlreadyMade = true;
                            break;
                        }
                    }

                    if (!setAlreadyMade)
                    {

                        sets.Add(GetItemSet(owner, playerUnits, enemyUnits, items[i].set));
                    }
                }
            }

            return sets;
        }

        public static ItemSet GetItemSet(PlayerCharacter owner, Damageable[] playerUnits, Damageable[] enemyUnits, Set set) {

            switch (set) {

                case Set.ProtocolDestroy:
                    return new ProtocolDestroy(owner, playerUnits, enemyUnits);

                default:
                    Debug.LogError("Attempted to GetItemSet that has not been handled " + set);
                    break;
            }

            return new ProtocolDestroy(owner, playerUnits, enemyUnits);
        } 

        // Always call base

        protected void base_constructor(PlayerCharacter owner, Damageable[] playerUnits, Damageable[] enemyUnits) {

            if (setName == null) {

                Debug.LogError("Set name not assigned");
            }

            this.owner = owner;
            this.playerUnits = playerUnits;
            this.enemyUnits = enemyUnits;
            this.setPieces = 1;
        }

        public virtual string GetDescriptionAtLevel(int level)
        {

            return "";
        }

        public void UpdateSetPieces()
        {

            setPieces++;
        }

        public Set GetSetName() {

            return setName;
        }

        public virtual string GetSetNameAsString()
        {

            return setName.ToString();
        }

        // Events that can be called on set

        public virtual void AfterBaseStatsSetup() { }
    }
}
