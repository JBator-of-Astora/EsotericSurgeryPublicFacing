using UnityEngine;

[CreateAssetMenu(fileName = "Reward", menuName = "Scriptable Objects/Reward")]
public class Reward : ScriptableObject
{

    public Texture2D icon;

    // Only 1 Reward Section Should be Non-Zero
    public int shavings;
    public int chips;
    public int drmKeys;
    public int fullz;

    public ItemData item;
    public string name;

    // End of Reward Section

    public Texture2D GetIcon()
    {

        return icon;
    }

    public void GiveReward(CurrencyContainer currencyContainer)
    {

        if (item != null)
        {

            ItemCreator creator = new ItemCreator();

            creator.GenerateItem(item);
        }

        currencyContainer.shavings += shavings;
        currencyContainer.chips += chips;
        currencyContainer.drmKeys += drmKeys;
        currencyContainer.fullz += fullz;
    } 
}
