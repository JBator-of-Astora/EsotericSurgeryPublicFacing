using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fangirl : Enemy
{
    void Start()
    {
        
        base.Awake();
    }

    protected override void set_skills() {

        skills = new List<Skill>();
        skills.Add(new Punch());
        skills.Add(new Worship());
    }   
}
