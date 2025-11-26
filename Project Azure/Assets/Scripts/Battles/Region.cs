using UnityEngine;
using Modifiers;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System;
using Random = UnityEngine.Random;

public class Region : MonoBehaviour
{
    public List<Encounter> level1Encounters;
    public List<Encounter> level2Encounters;
    public List<Encounter> level3Encounters;

    public List<ModifierName> regionalModifiers;    
    public int modifierCount;

    public List<Battle> battles;
    public int battleCount;

    public string regionName;

    public static event Action<List<Battle>> regionSelected;

    public RectTransform rectTransform;
    private bool regionSelectMode;

    void Awake() {

        RegionSelectController.sceneStart += setup;
        regionSelectMode = true; 

        regionSelected += exit_region_select_mode;
        BattleSelector.exitedSelection += enter_region_select_mode;  
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained && regionSelectMode && Input.GetKeyDown(KeyCode.Mouse0)) {

            regionSelected?.Invoke(battles);
        }
    }

    private void exit_region_select_mode(List<Battle> battles) {

        regionSelectMode = false;
    }

    private void enter_region_select_mode() {

        regionSelectMode = true;
    }

    private void setup(bool battleCompleted, int battlesPerRegion) {

        battleCount = battlesPerRegion;

        if (battleCompleted) {

            generate_battles();
        } 

        load_battles();
    }

    private Battle generate_battle() {

        List<Encounter> encounters = new List<Encounter>();

        encounters.Add(level1Encounters[Random.Range(0, level1Encounters.Count)]);
        encounters.Add(level2Encounters[Random.Range(0, level2Encounters.Count)]);
        encounters.Add(level3Encounters[Random.Range(0, level3Encounters.Count)]);

        List<ModifierName> modifiers = new List<ModifierName>();

        if (modifierCount >= regionalModifiers.Count) {

            modifiers = regionalModifiers;
        } else {

            for (int i = 0; i < modifierCount; i++) {

                ModifierName newModifier;

                do {

                    newModifier = regionalModifiers[Random.Range(0, regionalModifiers.Count)];
                } while (ModifierPresent(newModifier, modifiers));

                modifiers.Add(newModifier);
            }
        }

        return new Battle(encounters, modifiers);
    }

    public bool ModifierPresent(ModifierName name, List<ModifierName> chosenModifiers) {

        
        for (int i = 0; i < chosenModifiers.Count; i++) {

            if (chosenModifiers[i] == name) {

                return true;
            }
        }

        return false;
    }

    private void generate_battles() {

        battles = new List<Battle>();

        for (int i = 0; i < battleCount; i++) {

            battles.Add(generate_battle());
        }

        save_battles();
    }

    private string create_path() {

        return Path.Combine(Application.persistentDataPath, regionName);
    }

    private void save_battles() {

        string path = create_path();

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        List<PersistentBattle> persistentBattles = new List<PersistentBattle>();

        for (int i = 0; i < battles.Count; i++) {

            persistentBattles.Add(battles[i].TransformIntoPersistentBattle());
        }

        formatter.Serialize(stream, persistentBattles);
        stream.Close();
    }

    private void load_battles() {

        string path = create_path();

        if (!File.Exists(path)) {

            generate_battles();
            save_battles();
        }

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Open);

        List<PersistentBattle> persistentBattles = formatter.Deserialize(stream) as List<PersistentBattle>;

        battles = new List<Battle>();

        for (int i = 0; i < persistentBattles.Count; i++) {

            battles.Add(persistentBattles[i].TransformIntoBattle());
        }

        stream.Close();
    }
}
