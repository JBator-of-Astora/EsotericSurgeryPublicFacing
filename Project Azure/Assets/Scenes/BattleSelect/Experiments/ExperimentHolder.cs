using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ExperimentHolder", menuName = "Scriptable Objects/ExperimentHolder")]
public class ExperimentHolder : ScriptableObject
{
    
    public List<ExperimentTier> experiments;
}
