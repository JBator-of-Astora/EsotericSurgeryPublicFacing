using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StatusTypes;

[CreateAssetMenu(fileName="New Status Effect Description", menuName="Custom Assets/ Status Effect Description")]
public class StatusEffectDescription : ScriptableObject
{
    public new string name;
    public string description;
    public List<StatusType> types;

    public bool HasType(StatusType type) {

        for (int i = 0; i < types.Count; i++) {

            if (type == types[i]) {

                return true;
            }
        }

        return false;
    }
}
