using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeefRelationship : StatusEffect
{

    // Updates to do be done. Will come back to this.
    /*
    public int energyGain;

    void Start() {

        base.Awake();
        startTurn += turn_start;
        relationshipEnd += end_relationship;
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

    private void take_damage(int ownerID, int damageTaken) {
        
        if (ownerID == connectedID) {

            statusEffectHolder.owner.ChangeEnergy(energyGain);
        }
    }
    */
}
