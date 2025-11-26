using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "SetData", menuName = "Custom Asset/SetData")]
public class SetData : ScriptableObject
{

    public List<string> setDescriptions;
    public List<int> setLevels;
}
