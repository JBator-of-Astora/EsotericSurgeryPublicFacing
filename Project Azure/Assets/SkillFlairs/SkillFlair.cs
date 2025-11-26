using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SkillFlair : MonoBehaviour
{

    // string is used to identify what flair was used by the skill
    public new string name;

    // This event is caught by the skill that used it
    public static event Action<string> endFlair;

    // Called by animation event
    public void EndFlair() {
       
       
        endFlair?.Invoke(name);
        Destroy(gameObject);
    }
}
