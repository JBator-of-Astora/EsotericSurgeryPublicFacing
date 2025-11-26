using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[CreateAssetMenu(fileName = "VendorStock", menuName = "Custom Assets/VendorStock")]
public class VendorStock : ScriptableObject, IEnumerable
{
    // Public so can be updated in inspector, but should be retrieved through getter method
    public List<SkillData> skills;

    // Updated lazily
    public List<bool> hasBeenBought;

    public void update_vendor() {

        while (skills.Count > hasBeenBought.Count) {

            hasBeenBought.Add(false);
        }

        foreach (SkillData skill in skills) {

            skill.vendorName = name;
        }
    } 

    public void removeSkill(SkillData skill) {
        
        if (skill.vendorName != name) {

            return;
        }

        for (int i = 0; i < skills.Count; i++) {

            if (skills[i].skillName == skill.skillName) {

                hasBeenBought[i] = true;
            }
        }
    }

    public IEnumerator GetEnumerator() {

        update_vendor();

        return new VendorEnumerator(skills, hasBeenBought);
    }

    public (SkillData, bool) GetAt(int i) {

        if (hasBeenBought.Count <= i) {

            Debug.LogError("hasBeenBought does not exist at index " + i);

            return (null, false);
        }

        return (skills[i], hasBeenBought[i]);
    }

    IEnumerator IEnumerable.GetEnumerator() {

        return (IEnumerator) GetEnumerator();
    }
}