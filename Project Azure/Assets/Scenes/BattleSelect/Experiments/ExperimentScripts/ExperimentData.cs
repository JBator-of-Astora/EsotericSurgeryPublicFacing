using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ExperimentData", menuName = "Scriptable Objects/ExperimentData")]
public class ExperimentData : ScriptableObject
{

    public new string name;
    public List<ExperimentIteration> iterations;

    public ExperimentIteration GetIteration(int index)
    {

        return iterations[index];
    }    
}
