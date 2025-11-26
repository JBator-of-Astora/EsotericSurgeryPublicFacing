using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using Modifiers;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using UnityEngine.SceneManagement;

public class MissionPreview : MonoBehaviour
{

    private VisualElement previewerRoot;

    private List<Button> encounterOneButtons;
    private List<Button> encounterTwoButtons;
    private List<Button> encounterThreeButtons;

    private List<Button> rewardsButtons;
    private ScrollView modifierScroll;
    private Label windowTitle;

    private Battle currentBattle;

    private Button deployButton;
    private Button exitButton;

    // Templates
    public VisualTreeAsset modifierAsset;

    public void SetupPreview(Battle battle, string title)
    {

        previewerRoot.style.display = DisplayStyle.Flex;
        windowTitle.text = title;

        setup_encounter(encounterOneButtons, rewardsButtons[0], battle.encounters[0], battle.minorRewards[0]);
        setup_encounter(encounterTwoButtons, rewardsButtons[1], battle.encounters[1], battle.minorRewards[1]);
        setup_encounter(encounterThreeButtons, rewardsButtons[2], battle.encounters[2], battle.mainReward);

        setup_modifier_scroll(battle.modifiers);

        currentBattle = battle;
    }

    private void setup_encounter(List<Button> enemyButtons, Button rewardButton, Encounter encounter, Reward reward)
    {

        for (int i = 0; i < encounter.enemies.Count; i++)
        {

            Damageable enemy = encounter.enemies[i].GetComponent<Damageable>();

            //enemyButtons[i].Clear();
            enemyButtons[i].iconImage = enemy.icon.texture;

            //.Add(new Image
            //{
            //    image = enemy.icon.texture,

            //});
        }

        rewardButton.iconImage = reward.GetIcon();
    }

    void Awake()
    {

        VisualElement root = this.GetComponent<UIDocument>().rootVisualElement;
        previewerRoot = root.Query<VisualElement>("MissionPreviewWindow");

        encounterOneButtons = setup_encounter_buttons(1);
        encounterTwoButtons = setup_encounter_buttons(2);
        encounterThreeButtons = setup_encounter_buttons(3);

        setup_reward_buttons();

        modifierScroll = previewerRoot.Query<ScrollView>("ModifierScroll");
        windowTitle = previewerRoot.Query<Label>("PreviewWindowTitle");

        deployButton = previewerRoot.Query<Button>("DeployButton");
        deployButton.clicked += deployButtonClicked;

        exitButton = previewerRoot.Query<Button>("MissionPreviewExit");
        exitButton.clicked += exitButtonClicked;
    }

    private List<Button> setup_encounter_buttons(int encounterNumber)
    {

        VisualElement encounter = previewerRoot.Query<VisualElement>("Encounter" + encounterNumber);

        List<Button> buttons = new List<Button>();

        for (int i = 1; i <= 4; i++)
        {

            buttons.Add(encounter.Query<Button>("Enemy" + i));
        }

        return buttons;
    }

    private void setup_reward_buttons()
    {

        rewardsButtons = new List<Button>();

        for (int i = 1; i <= 3; i++)
        {

            rewardsButtons.Add(previewerRoot.Query<Button>("RewardButton" + i));
        }
    }

    private void setup_modifier_scroll(List<ModifierName> modifiers)
    {

        modifierScroll.Clear();

        foreach (ModifierName name in modifiers)
        {

            VisualElement modifier = modifierAsset.Instantiate();

            Button modifierButton = modifier.Query<Button>("ModifierButton");
            modifierButton.text = ModifierSetter.GetModifierAsString(name);

            modifierScroll.Add(modifier);
        }
    }

    private void deployButtonClicked()
    {

        string path = Application.persistentDataPath + "/battleInfo";

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, currentBattle.TransformIntoPersistentBattle());
        stream.Close();

        SceneManager.LoadScene("BattleScene");
    }
    
    private void exitButtonClicked()
    {

        previewerRoot.style.display = DisplayStyle.None;
    }
}
