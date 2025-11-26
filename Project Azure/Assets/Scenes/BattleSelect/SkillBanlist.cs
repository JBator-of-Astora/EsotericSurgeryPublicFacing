using UnityEngine;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public class SkillBanlist : MonoBehaviour
{

    public SkillList skills;
    public List<string> banlist;

    private static string banlistPath = "/banlist";

    public void SetupBanlist()
    {

        load_banlist();
    }

    public void SetupNewBanlist()
    {

        banlist = new List<string>();

        if (skills.skillName.Count > 25)
        {

            // TODO
        }
    }

    private void save_banlist()
    {

        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + banlistPath;

        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, banlist);
        stream.Close();
    }

    private void load_banlist()
    {

        string path = Application.persistentDataPath + banlistPath;

        if (File.Exists(path))
        {

            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            banlist = formatter.Deserialize(stream) as List<string>;
        }
        else
        {

            // Players might mess with files. Let them have this one
            // SetupNewBanlist();
            // TODO
        }
    }
}
