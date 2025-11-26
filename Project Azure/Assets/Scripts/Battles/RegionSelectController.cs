using UnityEngine;
using System;

public class RegionSelectController : MonoBehaviour
{

    public BetweenSceneFlags flags;

    public static event Action<bool, int> sceneStart;
    public int battlesPerRegion;

    void Start() {

        sceneStart?.Invoke(flags.battleCompleted, battlesPerRegion);
        flags.battleCompleted = false;
    }
}
