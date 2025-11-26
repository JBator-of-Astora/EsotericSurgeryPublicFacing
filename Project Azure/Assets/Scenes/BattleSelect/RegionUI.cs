using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public class RegionUI : MonoBehaviour
{

    public RegionNew region;
    public MissionPreview missionPreview;

    private VisualElement regionRoot;
    private List<Button> missionButtons;

    private List<Battle> battles;

    // Used to query for buttons. Inbetween stage name and number.
    // Area Name + midfix + buttonNum
    private static string missionButtonMidfix = "_Mission";
    private static int modifierCount = 1;
    private static int numBattles = 4;

    void Awake()
    {

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        regionRoot = root.Query<VisualElement>(region.name);

        Label regionTitle = regionRoot.Query<Label>("AreaTitle");
        regionTitle.text = region.name;

        setup_mission_buttons();

        BattleSelectUI.battleCompletedFlag += setup_battles;
    }

    private void setup_battles(bool battleCompleted)
    {

        if (battleCompleted)
        {

            battles = region.GenerateLevels(modifierCount, numBattles);
            save_battles();
        }
        else
        {

            load_battles();
        }
    }

    private void load_battles()
    {

        string path = get_battles_path();

        if (File.Exists(path))
        {

            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            List<PersistentBattle> persistentBattles = formatter.Deserialize(stream) as List<PersistentBattle>;

            battles = new List<Battle>();

            foreach (PersistentBattle persistentBattle in persistentBattles)
            {

                battles.Add(persistentBattle.TransformIntoBattle());
            }
        }
        else
        {
            // TODO
        }
    }

    private void save_battles()
    {

        BinaryFormatter formatter = new BinaryFormatter();
        string path = get_battles_path();

        FileStream stream = new FileStream(path, FileMode.Create);

        List<PersistentBattle> persistentBattles = new List<PersistentBattle>();

        foreach (Battle battle in battles)
        {

            persistentBattles.Add(new PersistentBattle(battle));
        }

        formatter.Serialize(stream, persistentBattles);
        stream.Close(); 
    }

    private string get_battles_path() {

        return Application.persistentDataPath + "/" + region.name;
    }

    private void setup_mission_buttons()
    {

        missionButtons = new List<Button>();

        for (int i = 1; i <= 4; i++)
        {

            missionButtons.Add(regionRoot.Query<Button>(region.name + missionButtonMidfix + i));
            missionButtons[i - 1].clicked += get_mission_button_action(i - 1);
        }
    }

    private System.Action get_mission_button_action(int buttonNum)
    {

        return () => { missionPreview.SetupPreview(battles[buttonNum], region.name + "_0" + (buttonNum + 1)); };
    }
}
