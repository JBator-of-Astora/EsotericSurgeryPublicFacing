using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class CharacterLoader
{

    private static string basicPath = "/characters";

    public static void UpdateUnlockedCharacters(CharacterPersistentData character)
    {

        string path = Application.persistentDataPath + "/charactersUnlocked";

        List<CharacterPersistentData> archive;

        if (File.Exists(path))
        {

            archive = get_archive_unlocked(path);
        }
        else
        {

            archive = new List<CharacterPersistentData>();
        }

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        archive.Add(character);

        formatter.Serialize(stream, archive);
        stream.Close();
    }

    public static List<ActuallyPersistentCharacterData> LoadCharacters()
    {

        string path = Application.persistentDataPath + "/battleCharacters";

        if (!File.Exists(path))
        {

            first_time_setup();
        }

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Open);

        List<ActuallyPersistentCharacterData> temp = formatter.Deserialize(stream) as List<ActuallyPersistentCharacterData>;

        stream.Close();

        return temp;
    }

    public static List<PlayerCharacter> LoadPlayerCharacters()
    {

        List<ActuallyPersistentCharacterData> characterData = LoadCharacters();
        List<PlayerCharacter> characters = new List<PlayerCharacter>();

        for (int i = 0; i < characterData.Count; i++)
        {
            
            GameObject unit = Resources.Load<GameObject>(characterData[i].name);

            unit = GameObject.Instantiate(unit, new Vector3(0, 0 ,50), new Quaternion(0f, 0f, 0f, 0f));

            characters.Add((PlayerCharacter)unit.GetComponent<Damageable>());
            characters[i].SetPersistentData(characterData[i], null, null);
        }

        return characters;
    }

    public static void SaveCharacters(List<CharacterPersistentData> characters)
    {

        List<ActuallyPersistentCharacterData> characterData = new List<ActuallyPersistentCharacterData>();

        string path = Application.persistentDataPath + "/battleCharacters";

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, characterData);
        stream.Close();
    }

    private static List<CharacterPersistentData> get_archive_unlocked(string path)
    {

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Open);

        List<CharacterPersistentData> temp = formatter.Deserialize(stream) as List<CharacterPersistentData>;

        stream.Close();

        return temp;
    }

    public static (List<GameObject>, List<CharacterPersistentData>) GetCharacterOptionsUnlocked()
    {

        List<GameObject> options = new List<GameObject>();
        List<CharacterPersistentData> archive = get_archive_unlocked(Application.persistentDataPath + "/charactersUnlocked");

        for (int i = 0; i < archive.Count; i++)
        {

            options.Add(Resources.Load<GameObject>(archive[i].name + "Option"));
            options[i].GetComponent<PlayerCharacter>().persistentData = archive[i];
        }

        return (options, archive);
    }

    public static void SaveBattleCharacters(List<PlayerCharacter> characters)
    {

        List<ActuallyPersistentCharacterData> characterData = new List<ActuallyPersistentCharacterData>();

        for (int i = 0; i < characters.Count; i++)
        {

            characterData.Add(characters[i].persistentData.CreatePersistentData());
        }

        string path = Application.persistentDataPath + "/battleCharacters";

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, characterData);
        stream.Close();
    }

    // Run if persistent data does not already exist
    private static void first_time_setup()
    {

        List<CharacterPersistentData> data = new List<CharacterPersistentData>();

        data.Add(new CharacterPersistentData("FangirlRed"));
        data.Add(new CharacterPersistentData("FangirlGreen"));
        data.Add(new CharacterPersistentData("FangirlPurple"));
        data.Add(new CharacterPersistentData("FangirlBlue"));

        SaveCharacters(data);
    } 
}