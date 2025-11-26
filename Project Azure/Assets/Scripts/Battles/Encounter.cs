using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Encounter : MonoBehaviour
{

    // Name should be the same as the name of the file
    public string name;
    public List<GameObject> enemies;

    // Used for if battle has multiple encounters
    public Encounter nextEncounter;
}
