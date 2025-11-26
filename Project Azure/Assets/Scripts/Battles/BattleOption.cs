using UnityEngine;
using Modifiers;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BattleOption : MonoBehaviour
{
    
    public List<EncounterDisplay> encounterDisplays;
    public ModifierList modifierList;

    public Button battleOptionButton;

    public Battle battle;

    void Start() {

        battleOptionButton.onClick.AddListener(battle_selected);
    }

    public void SetupDisplay(Battle battle) {

        this.battle = battle;

        for (int i = 0; i < encounterDisplays.Count; i++) {
                
            encounterDisplays[i].SetUI(battle.encounters[i]);
        }

        modifierList.SetModifierList(battle.modifiers);
    }

    private void battle_selected() {

        string path = Path.Combine(Application.persistentDataPath, "battleInfo");

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, battle.TransformIntoPersistentBattle());
        stream.Close();

        SceneManager.LoadScene("BattleScene");
    }
}
