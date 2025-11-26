using UnityEngine;
using UnityEngine.UIElements;
using Bloom;
using System.Collections.Generic;
using System;

public class SkillSelector : MonoBehaviour
{

    // Elements
    private VisualElement selectorRoot;
    private Label skillTitle;
    private VisualElement scrollView;
    private VisualElement bloomField;
    private Label skillDescription;

    // Templates
    public VisualTreeAsset skillAsset;
    public VisualTreeAsset usedSkillAsset;
    public VisualTreeAsset usedByCharacterAsset;

    // Misc
    public RangeBoxSetter rangeBoxSetter;
    private List<PlayerCharacter> rigs;
    private int index;
    private int skillIndex;
    public List<VendorStock> vendors;

    public static event Action skillUpdated;

    void Start()
    {

        selectorRoot = this.GetComponent<UIDocument>().rootVisualElement.Query<VisualElement>("SkillSelectWindow");

        selectorRoot.style.display = DisplayStyle.None;

        Button exitButton = selectorRoot.Query<Button>("SkillSelectExitButton");
        exitButton.clicked += () => exit_clicked();

        skillTitle = selectorRoot.Query<Label>("SkillTitle");
        scrollView = selectorRoot.Query<VisualElement>("SkillScroll");
        bloomField = selectorRoot.Query<VisualElement>("BloomContainer");
        skillDescription = selectorRoot.Query<Label>("SkillDescription");
    }

    public void OpenSelector(List<PlayerCharacter> rigs, int rigIndex, int skillIndex)
    {

        this.rigs = rigs;
        this.index = rigIndex;
        this.skillIndex = skillIndex;

        selectorRoot.style.display = DisplayStyle.Flex;

        set_skills();
    }

    private void PointerOverHandler(PointerOverEvent evt, SkillData skillData)
    {

        show_description(skillData);
    }

    private System.Action get_skill_button_action(SkillData data) {

        return () =>
        {
            
            rigs[index].EquipSkill(data, skillIndex);
            set_skills();
            skillUpdated?.Invoke();
        };
    }

    private void set_skills()
    {

        scrollView.Clear();

        for (int i = 0; i < vendors.Count; i++)
        {

            // Add branch for if vendor is selected

            VendorStock current = vendors[i];

            current.update_vendor();

            for (int j = 0; j < current.skills.Count; j++)
            {

                if (current.hasBeenBought[j])
                {

                    add_skill_to_scroll_view(current.skills[j]);
                }
            }
        }
    }

    private void add_skill_to_scroll_view(SkillData skillData)
    {

        VisualElement skill;

        if (check_skill_in_rig(rigs[index], skillData))
        {

            skill = usedByCharacterAsset.Instantiate();
        }
        else if (check_skill_in_any_rig(skillData))
        {

            skill = usedSkillAsset.Instantiate();
        }
        else
        {

            skill = skillAsset.Instantiate();
        }

        Button skillButton = skill.Query<Button>("SkillButton");
        skillButton.text = skillData.skillName;
        skillButton.clicked += get_skill_button_action(skillData);

        skillButton.RegisterCallback<PointerOverEvent, SkillData>(PointerOverHandler, skillData);

        scrollView.Add(skill);
    }
    
    private bool check_skill_in_any_rig(SkillData skill) {

        foreach (PlayerCharacter character in rigs)
        {

            if (check_skill_in_rig(character, skill))
            {

                return true;
            }
        }

        return false;
    }

    private bool check_skill_in_rig(PlayerCharacter character, SkillData skill) {

        List<SkillData> skills = character.GetSkills();

        foreach (SkillData playerSkill in skills)
        {

            if (playerSkill != null)
            {
                
                if (playerSkill.skillName == skill.skillName)
                {

                    return true;
                }
            }
        }

        return false;
    }

    private void show_description(SkillData data)
    {

        skillTitle.text = data.skillName;
        
        rangeBoxSetter.SetRangeBoxes(selectorRoot, data);

        bloomField.Clear();
        bloomField.Add(BloomUIGetter.GetUIElement(data.pattern).Instantiate());

        skillDescription.text = data.description;
    }

    private void exit_clicked()
    {

        selectorRoot.style.display = DisplayStyle.None;
    }
}
