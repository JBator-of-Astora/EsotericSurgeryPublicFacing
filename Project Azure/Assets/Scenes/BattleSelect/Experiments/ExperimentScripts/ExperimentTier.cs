using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ExperimentTier", menuName = "Scriptable Objects/ExperimentTier")]
public class ExperimentTier : ScriptableObject
{

    // Can also add logic for story when tier is unlocked
    public bool unlocked = false;

    public List<ExperimentData> data;
    public string tierName;
}
