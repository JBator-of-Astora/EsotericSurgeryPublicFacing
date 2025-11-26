using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Encounter Data", menuName = "Custom Assets/Encounter Data")]
// There is mean to be one copy of this that is modified. Battle controller loads encounter using this data set before encounter starts
public class EncounterData : ScriptableObject
{
    
    /*
      6 3 0
      7 4 1
      8 5 2
    */

    public List<string> playerCharacters;
    
    public List<string> character1Skills;
    public List<string> character2Skills;
    public List<string> character3Skills;
    public List<string> character4Skills;
    
    public List<string> enemyCharacters;
}
