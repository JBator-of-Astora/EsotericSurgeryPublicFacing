using UnityEngine;
using System.Collections.Generic;

public class SkillScroller : MonoBehaviour
{
    
    public SkillList skillList;
    private List<SkillCharacterSelect> skills;

    void Start()
    {
        
        load_skills();
    }

    private void load_skills() {

        List<string> skillNames = skillList.skillName;
        skills = new List<SkillCharacterSelect>();
        
        for (int i = 0; i < skillNames.Count; i++) {

            GameObject temp = Resources.Load<GameObject>("Character Select " + skillNames[i]);

            temp = Instantiate(temp);
            temp.transform.SetParent(transform, true);
            temp.transform.localScale = new Vector3(1, 1, 1);

            skills.Add(temp.GetComponent<SkillCharacterSelect>());
        }
    }
}
