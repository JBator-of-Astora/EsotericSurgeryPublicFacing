using UnityEngine;
using Modifiers;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BattleSceneImports", menuName = "Scriptable Objects/BattleSceneImports")]
public class BattleSceneImports : ScriptableObject
{
    
    public ExperimentIteration experimentIteration;

    public List<GameObject> GetEnemiesForStage(int stageNum) {

        return experimentIteration.GetEnemiesForStage(stageNum);
    }

    public List<ModifierName> GetModifiers() {

        return experimentIteration.GetModifiers();
    }
}
