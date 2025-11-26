using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class CharacterSelectionPane : MonoBehaviour
{

    public GameObject modifierPaneObject;
    private ModifierPane modifierPane;

    private List<PlayerCharacter> characters;

    public List<SelectionPane> selectionPanes; 
    
    // Tracks when we are using modifier pane, so UI is locked when that is open
    bool inModifierPane;

    void Start() {

        characters = new List<PlayerCharacter>();
        modifierPane = modifierPaneObject.GetComponent<ModifierPane>();

        SelectionPane.characterSelected += on_character_selected;
        ModifierPane.finishedModifying += on_modification_finished;

        setup_characters();
    }

    private void setup_characters() {

        /*
        List<CharacterPersistentData> persistentCharacters = CharacterLoader.LoadCharacters();

        for (int i = 0; i < persistentCharacters.Count; i++) {

            GameObject character = Resources.Load<GameObject>(persistentCharacters[i].name);

            character = Instantiate(character); 

            characters.Add(character.GetComponent<PlayerCharacter>());

            selectionPanes[i].SetCharacter(characters[i]);
            selectionPanes[i].UpdateDisplay();
        }

        modifierPane.SetupModificationPane(characters);
        */
    }

    private void on_character_selected(int number) {

        if (!inModifierPane) {

            inModifierPane = true;

            modifierPaneObject.SetActive(true);
            modifierPane.SetCharacter(number);
        }
    }

    private void on_modification_finished() {

        inModifierPane = false;
        modifierPaneObject.SetActive(false);

        for (int i = 0; i < selectionPanes.Count; i++) {

            selectionPanes[i].UpdateDisplay();
        }

        save_character_data();
    }

    private void save_character_data() {

        List<ActuallyPersistentCharacterData> characterData = new List<ActuallyPersistentCharacterData>();

        for (int i = 0; i < characters.Count; i++) {

            characterData.Add(characters[i].persistentData.CreatePersistentData());
        }

        string path = Application.persistentDataPath + "/battleCharacters";

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, characterData);
        stream.Close();
    }
}