using System.Collections;
using System.Collections.Generic;
using SkillTypes;
using UnityEngine;

public class Dummy : Enemy
{
    void Start(){

        base.Awake();

    }

    protected override void set_skills()
    {
        skills = new List<Skill>();
        for( int i = 0; i < 4; i++){
            skills.Add(new Skill());
        }
    }
}
