using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System;

public class BattleSelectUI : MonoBehaviour
{

    public CharacterModifier characterModifier;
    public static event Action<bool> battleCompletedFlag;

    public BetweenSceneFlags flags;
    public SkillBanlist banlist;

    private VisualElement root;

    // Possible Windows to Check
    private VisualElement modifierRoot;

    void Start()
    {

        root = this.GetComponent<UIDocument>().rootVisualElement;

        modifierRoot = root.Query<VisualElement>("CharacterModifier");
        setup_rig_buttons();

        new_generation();
    }

    private void new_generation()
    {

        if (flags.battleCompleted)
        {

            banlist.SetupBanlist();
            battleCompletedFlag?.Invoke(flags.battleCompleted);
            flags.battleCompleted = true;
        }
    }

    // Returns true if window is open
    private bool check_windows()
    {

        if (modifierRoot.style.display != DisplayStyle.None)
        {

            return true;
        }

        return false;
    }

    private void setup_rig_buttons()
    {

        for (int i = 1; i <= 4; i++)
        {

            Button rigButton = root.Query<Button>("RIG_00" + i);
            rigButton.clicked += getRigButtonAction(i);
        }
    }

    private System.Action getRigButtonAction(int num)
    {

        return () =>
        {

            if (check_windows())
            {

                return; 
            }

            characterModifier.OpenModifier(num);
        };
    }
}
