using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collabing : StatusEffect
{

    // Will update later
    /*
    public int energyGain;
    public float damageAmount;
    // Flag to make sure we don't take damage off of a damage reflection

    public bool reflecting;
    public bool reflectingEnergy;

    void Start() {

        base.Awake();
        startTurn += turn_start;
        relationshipEnd += end_relationship;
        energyGained += gain_energy;
        damageTaken += take_damage;
    }

    private void turn_start(Damageable starter) {

        if (starter.gameObject.GetInstanceID() == parentId) {

            turns--;
            numberElement.text = turns.ToString();

            if (turns == 0) {

                relationshipEnd?.Invoke(parentId, connectedID, description.name);
                statusEffectHolder.FinishEffect(description.name);
            }
        }
    }

    private void end_relationship(int ownerID, int relatedID, string name) {

        if (description.name == name && ownerID == parentId && relatedID == connectedID) {

            statusEffectHolder.FinishEffect(description.name);
        }
    }

    private void gain_energy(int ownerID, int energyChange) {

        if (ownerID == connectedID) {

            if (reflectingEnergy) {

                reflectingEnergy = false;
            } else {

                reflectingEnergy = true;
                statusEffectHolder.owner.ChangeEnergy(energyGain);
            }
        }
    }

    private void take_damage(int ownerID, int damageTaken) {

        if (ownerID == connectedID) {

            if (reflecting) {

                reflecting = false;
            } else {

                reflecting = true;
                statusEffectHolder.owner.TakePercentageDamage(damageAmount);
            }
        }
    }
    */
}
