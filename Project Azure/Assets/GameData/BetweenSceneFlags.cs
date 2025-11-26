using UnityEngine;

[CreateAssetMenu(fileName = "BetweenSceneFlags", menuName = "Custom Assets/BetweenSceneFlags")]

// For sharing basic data between scenes like where player was when they last played, so
// the opens to that scene, and whether player completed a battle so things are not reset
public class BetweenSceneFlags : ScriptableObject
{
    
    // Will be set to false after new battles are generated
    // So players cannot just reopen region pane to get new battles
    public bool battleCompleted;
}
