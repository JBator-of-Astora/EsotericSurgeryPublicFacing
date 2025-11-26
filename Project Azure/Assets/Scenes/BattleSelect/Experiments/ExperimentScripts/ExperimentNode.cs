using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ExperimentNode", menuName = "Scriptable Objects/ExperimentNode")]
public class ExperimentNode : ScriptableObject
{

    public List<ExperimentIteration> iterations;


}
