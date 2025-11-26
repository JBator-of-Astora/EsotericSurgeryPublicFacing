using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class HubMenuUI : MonoBehaviour
{
    public CurrencyContainer currencyContainer;

    private VisualElement root;

    private Label soulShavings;
    private Label chips;
    private Label drmKeys;
    private Label fullz;

    void Start()
    {

        root = GetComponent<UIDocument>().rootVisualElement;

        Button marketButton = root.Query<Button>("MarketButton");
        Button equipmentButton = root.Query<Button>("EquipmentButton");
        Button rigButton = root.Query<Button>("RigButton");

        marketButton.clicked += () => { SceneManager.LoadScene("Market"); };
        rigButton.clicked += () => { SceneManager.LoadScene("BattleSelect"); };
        
        soulShavings = root.Query<Label>("ShavingsField");
        chips = root.Query<Label>("ChipsField");
        drmKeys = root.Query<Label>("KeysField");
        fullz = root.Query<Label>("FullzField");

        update_currencies();
    }

    private void update_currencies()
    {

        soulShavings.text = currencyContainer.shavings.ToString();
        chips.text = currencyContainer.chips.ToString();
        drmKeys.text = currencyContainer.drmKeys.ToString();
        fullz.text = currencyContainer.fullz.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
