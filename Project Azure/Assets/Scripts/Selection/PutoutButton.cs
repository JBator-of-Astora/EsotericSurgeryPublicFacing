using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PutoutButton : HovereableButton
{

    public CharacterPane characterPane;

    public static event Action<int, PlayerCharacter, Sprite> sendCharacter;

    public override void ButtonPressed() {

        sendCharacter?.Invoke(characterPane.GetCurrentIndex(), characterPane.GetCurrentPlayerCharacter(), characterPane.GetCurrentIcon());
    }
}
