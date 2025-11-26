using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Bloom;
using SkillTypes;
using TargettingTypes;

[CreateAssetMenu(fileName="New Skill Data", menuName="Custom Assets/Skill Data")]
public class SkillData : ScriptableObject
{

    // Costs to buy
    public int shavings = 1;
    public int chips = 2;
    public int drmKeys = 3;
    public int fullz = 4;

    public TargettingType targettingType;
    public Sprite sprite;
    public string skillName;
    public string description;
    public BloomPattern pattern;
    public int distanceMin;
    public int distanceMax;
    public int up;
    public int down;
    public bool behindRow;
    public bool backRow;
    public int damageValue;
    public int healingValue;
    public int buffValue;
    public int debuffValue;
    public int cost;
    public int activations = 1;

    public string vendorName;

    public List<SkillType> types;

    public List<GameObject> flairs;

    public List<float> scalings;

    public bool HasType(SkillType type) {

        for (int i = 0; i < types.Count; i++) {

            if (types[i] == type) {

                return true;
            }
        }

        return false;
    }
}
