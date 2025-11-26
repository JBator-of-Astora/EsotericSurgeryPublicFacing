using System.Collections.Generic;
using System.Collections;

public class VendorEnumerator: IEnumerator
{

    private List<SkillData> skills;
    private List<bool> beenBought;
    private int position = -1;

    public VendorEnumerator(List<SkillData> skills, List<bool> beenBought) {

        this.skills = skills;
        this.beenBought = beenBought;
    }

    public bool MoveNext() {

        position++;
        return (position < skills.Count);
    }

    public void Reset() {

        position = -1;
    }

    public (SkillData, bool) Current {

        get {return (skills[position], beenBought[position]);}
    }

    object IEnumerator.Current {

        get {return Current;}
    }
}