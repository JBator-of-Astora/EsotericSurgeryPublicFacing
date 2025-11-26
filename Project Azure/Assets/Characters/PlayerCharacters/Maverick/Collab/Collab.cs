using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Inherits Beef because Active, Additional Conditions, and On Animation Event are the same
public class Collab : Beef
{
    List<int> withinPattern;

   protected override void on_flair_end(string name) {

        if (!active) {

            return;
        }

        target.AddRelationship("Collabing", playerUnitsParam[charSlotParam].gameObject.GetInstanceID());
        playerUnitsParam[charSlotParam].AddRelationship("Collabing", target.gameObject.GetInstanceID());

        active = false;
        skillFinished?.Invoke();
    }
}
