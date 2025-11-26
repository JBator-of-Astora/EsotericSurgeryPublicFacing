using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitBattleButton : HovereableButton
{
    public SelectSceneSaveSystem saveSystem;

    void Start()
    {
        
        base.Start();
    }

    void Update()
    {
        
        base.Update();
    }

    public override void ButtonPressed() {

        Debug.Log("Battle Exited");
        saveSystem.SaveScene();
    }
}
