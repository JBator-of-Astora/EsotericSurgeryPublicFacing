using StatTypes;
using UnityEngine.UIElements;

[System.Serializable]
public class Stat
{
    public int value;
    public StatType type;

    public Stat(int value, StatType type)
    {

        this.value = value;
        this.type = type;
    }

    public void SetStatText(Label label)
    {

        switch (type)
        {

            case StatType.Health:
                label.text = "+" + value + " Health";
                break;

            case StatType.Defense:
                label.text = "+" + value + " Defense";
                break;

            case StatType.Dodge:
                label.text = "+" + value + " Dodge";
                break;

            case StatType.Creation:
                label.text = "+" + value + " Creation";
                break;

            case StatType.Destruction:
                label.text = "+" + value + " Destruction";
                break;

            case StatType.CriticalChance:
                label.text = "+" + value + "%" + " Crit Chance";
                break;

            case StatType.Speed:
                label.text = "+" + value + " Speed";
                break;
        }
    }
}
