using UnityEngine;

[CreateAssetMenu(fileName = "Description", menuName = "Scriptable Objects/Description")]
public class Description : ScriptableObject
{

    [TextArea(100, 1000)]
    public string description;
}
