using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using ItemTypes;

public class CharacterModifier : MonoBehaviour
{

    private VisualElement modifierRoot;
    private List<PlayerCharacter> rigs;
    private PlayerCharacter current;
    private int index;

    // Stats Elements
    private Label health;
    private Label defense;
    private Label dodge;
    private Label destruction;
    private Label creation;
    private Label critChance;
    private Label speed;

    // Item Elements
    private Button cpu;
    private Button apg;
    private Button engine;
    private Button arms;
    private Button legs;
    private Button coolingSystem;

    // Skill Elements
    private List<Button> skills;

    // Other
    private Label title;
    public SkillSelector skillSelector;
    public ItemSelector itemSelector;

    void Start()
    {

        modifierRoot = this.GetComponent<UIDocument>().rootVisualElement.Query("CharacterModifier");
        modifierRoot.style.display = DisplayStyle.None;

        Button exitButton = modifierRoot.Query<Button>("ModifierExit");
        exitButton.clicked += () => exit_clicked();

        health = modifierRoot.Query<Label>("HealthValue");
        defense = modifierRoot.Query<Label>("DefenseValue");
        dodge = modifierRoot.Query<Label>("DodgeValue");
        destruction = modifierRoot.Query<Label>("DestructionValue");
        creation = modifierRoot.Query<Label>("CreationValue");
        critChance = modifierRoot.Query<Label>("CritValue");
        speed = modifierRoot.Query<Label>("SpeedValue");

        title = modifierRoot.Query<Label>("WindowTitle");
        setup_skill_buttons();
        setup_module_buttons();

        rigs = CharacterLoader.LoadPlayerCharacters();

        SkillSelector.skillUpdated += update_skill_buttons;
        SkillSelector.skillUpdated += save_changes;

        ItemSelector.equipmentUpdated += update_module_buttons;
        ItemSelector.equipmentUpdated += save_changes;
    }

    private void save_changes()
    {

        CharacterLoader.SaveBattleCharacters(rigs);
    }

    private void setup_module_buttons()
    {

        cpu = modifierRoot.Query<Button>("CPUButton");
        apg = modifierRoot.Query<Button>("APGButton");
        engine = modifierRoot.Query<Button>("EngineButton");
        arms = modifierRoot.Query<Button>("ArmButton");
        legs = modifierRoot.Query<Button>("LegButton");
        coolingSystem = modifierRoot.Query<Button>("CoolingSystemButton");

        cpu.clicked += get_module_button_action(ItemType.CPU);
        apg.clicked += get_module_button_action(ItemType.APG);
        engine.clicked += get_module_button_action(ItemType.Engine);
        arms.clicked += get_module_button_action(ItemType.Arms);
        legs.clicked += get_module_button_action(ItemType.Legs);
        coolingSystem.clicked += get_module_button_action(ItemType.CoolingSystem);
    }

    private void update_module_buttons()
    {

        List<ItemData> itemData = current.GetItemData();

        set_module_text(cpu, itemData[0]);
        set_module_text(coolingSystem, itemData[1]);
        set_module_text(arms, itemData[2]);
        set_module_text(engine, itemData[3]);
        set_module_text(legs, itemData[4]);
        set_module_text(apg, itemData[5]);

        set_stats();
    }

    private void set_module_text(Button module, ItemData data) {

        if (data == null)
        {

            module.text = "";
        }
        else
        {

            module.text = data.name;
        }
    }

    private System.Action get_module_button_action(ItemType type)
    {

        return () => { itemSelector.OpenSelector(rigs, index, type); };
    }

    private void setup_skill_buttons()
    {

        skills = new List<Button>();

        for (int i = 1; i <= 4; i++)
        {

            skills.Add(modifierRoot.Query<Button>("SkillButton" + i));
            skills[i - 1].clicked += get_skill_button_action(i);
        }
    }

    private void update_skill_buttons()
    {

        for (int i = 0; i < skills.Count; i++)
        {

            SkillData temp = current.GetSkillAtIndex(i);

            if (temp == null)
            {

                skills[i].text = "";
            }
            else
            {

                skills[i].text = temp.skillName;
            }
        }
    }

    private System.Action get_skill_button_action(int buttonNum)
    {

        return () => { skillSelector.OpenSelector(rigs, index, buttonNum - 1); };
    }

    private void exit_clicked()
    {

        modifierRoot.style.display = DisplayStyle.None;
    }

    public void OpenModifier(int rigNum)
    {

        modifierRoot.style.display = DisplayStyle.Flex;

        current = rigs[rigNum - 1];
        index = rigNum - 1;

        title.text = "RIG_00" + rigNum.ToString();

        set_stats();
        update_module_buttons();
        update_skill_buttons();
    }

    private void set_stats()
    {

        health.text = current.GetMaxHealth().ToString();
        defense.text = current.GetDefense().ToString();
        dodge.text = current.GetDodge().ToString() + "%";
        destruction.text = current.GetDestruction().ToString();
        creation.text = current.GetCreation().ToString();
        critChance.text = current.GetCritChance().ToString() + "%";
        speed.text = current.GetSpeed().ToString();
    }
}
