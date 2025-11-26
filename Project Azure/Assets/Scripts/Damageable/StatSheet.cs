using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Stats Sheet", menuName = "Custom Assets/Stats Sheet")]
public class StatSheet : ScriptableObject
{
    public int health;
    public int destruction;
    public int creation;
    public int speed;
    public int defense;
    public int crit;
    public int dodge;
}