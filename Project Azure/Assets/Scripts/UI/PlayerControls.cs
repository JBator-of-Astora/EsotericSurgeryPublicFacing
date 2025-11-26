using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UI;
using UnityEngine.UIElements;
using System;

public class PlayerControls : MonoBehaviour
{
    //public Image skill1;
    //public Image skill2;
    //public Image skill3;
    //public Image skill4;

    public UIDocument document;

    private VisualElement root;
    private List<Button> skillButtons;
    private List<Label> skillLabels;

    private static string skillButtonPrefix = "SkillButton";
    private static int numSkillButtons = 4;

    public static event Action<int> skillClicked;
    void Awake()
    {

        root = document.rootVisualElement;

        skillButtons = new List<Button>();
        skillLabels = new List<Label>();

        for (int i = 1; i <= numSkillButtons; i++)
        {

            skillButtons.Add(root.Query<Button>(skillButtonPrefix + i));
            skillLabels.Add(skillButtons[i - 1].Query<Label>("Name"));

            skillButtons[i - 1].clicked += getSkillButtonAction(i);
        }
    }

    System.Action getSkillButtonAction(int index)
    {

        return () => skillClicked?.Invoke(index);
    }

    public void Setup(PlayerCharacter unit)
    {

        for (int i = 0; i < numSkillButtons; i++)
        {

            
            skillLabels[i].text = unit.skills[i].getSkillData().skillName;
        }
        /*
        skill1.enabled = true;
        skill2.enabled = true;
        skill3.enabled = true;
        skill4.enabled = true;

        skill1.sprite = unit.skills[0].getSkillData().sprite;
        skill2.sprite = unit.skills[1].getSkillData().sprite;
        skill3.sprite = unit.skills[2].getSkillData().sprite;
        skill4.sprite = unit.skills[3].getSkillData().sprite;
        */
    }

    public void Hide() {

        //skill1.enabled = false;
        //skill2.enabled = false;
        //skill3.enabled = false;
        //skill4.enabled = false;
    }
}
