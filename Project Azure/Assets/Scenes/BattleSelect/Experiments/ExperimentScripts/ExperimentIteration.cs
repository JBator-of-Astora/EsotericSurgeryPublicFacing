using UnityEngine;
using System.Collections.Generic;
using Modifiers;

[CreateAssetMenu(fileName = "ExperimentIteration", menuName = "Scriptable Objects/ExperimentIteration")]
public class ExperimentIteration : ScriptableObject
{

    public bool completed = false;
    public List<List<string>> lastCompletedLoadout;
    public List<ExperimentStage> stages;
    public List<ModifierName> modifiers;
    public List<Reward> rewards;
    // Area for story stuff

    // Getters - Provides some encapsulation
    public List<GameObject> GetEnemiesForStage(int stageNum) {

        return stages[stageNum].enemies;
    }

    public List<ModifierName> GetModifiers() {

        return modifiers;
    }

    public List<Reward> GetRewards() {

        return rewards;
    }
}
