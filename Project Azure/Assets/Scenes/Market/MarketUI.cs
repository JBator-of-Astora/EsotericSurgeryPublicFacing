using UnityEngine;
using UnityEngine.UIElements;
using Bloom;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class MarketUI : MonoBehaviour
{
    private VisualElement root;
    private VisualElement scrollView;
    // Templates
    public VisualTreeAsset buyableItemTemplate;

    // Other
    public List<VendorStock> vendors;
    public CurrencyContainer currencyContainer;
    public RangeBoxSetter rangeBoxSetter;

    void Start() {

        root = GetComponent<UIDocument>().rootVisualElement;
        scrollView = root.Query<ScrollView>("ItemArea");

        setupVendors();
        updateCurrency();

        Button exitButtonMarket = root.Query<Button>("ExitButtonMarket");
        exitButtonMarket.clicked += () => SceneManager.LoadScene("HubMenu");

        Button exitButtonCall = root.Query<Button>("ExitButtonCall");
        exitButtonCall.clicked += () => SceneManager.LoadScene("HubMenu");
    }

    private void attemptToBuy(VisualElement element, SkillData data) {

        if (data.shavings <= currencyContainer.shavings && data.chips <= currencyContainer.chips && data.drmKeys <= currencyContainer.drmKeys && data.fullz <= currencyContainer.fullz) {

            currencyContainer.shavings -= data.shavings;
            currencyContainer.chips -= data.chips;
            currencyContainer.drmKeys -= data.drmKeys;
            currencyContainer.fullz -= data.fullz;

            for (int i = 0; i < vendors.Count; i++) {

                vendors[i].removeSkill(data);
            }

            element.RemoveFromHierarchy();
            updateCurrency();
        }
    }

    private void updateCurrency() {

        setLabelText(root, "Shavings: " + currencyContainer.shavings.ToString(), "SoulShavings");
        setLabelText(root, "Chips: " + currencyContainer.chips.ToString(), "Chips");
        setLabelText(root, "DRM Keys: " + currencyContainer.drmKeys.ToString(), "DRMKeys");
        setLabelText(root, "Fullz: " + currencyContainer.fullz.ToString(), "Fullz");
    }

    private void setupVendors() {

        for (int i = 0; i < vendors.Count; i++) {
            
            // Makes sure bool list of skills that have been bought have new entries for newly added skills. Defaults to not bought
            vendors[i].update_vendor();

            Button vendorButton = root.Query<Button>("VendorButton" + i);
            vendorButton.clicked += GetBuyableLambda(i);
        }
    }

    private System.Action GetBuyableLambda(int index) {

        return () => {updateBuyableItems(vendors[index]);};
    }

    private void updateBuyableItems(VendorStock vendor) {

        setLabelText(root, vendor.name, "VendorName");

        scrollView.Clear();   

        for (int i = 0; i < vendor.skills.Count; i++) {

            (SkillData, bool) skill = vendor.GetAt(i);
        
            if (!skill.Item2) {

                addBuyableItem(skill.Item1);
            }
        }
    }

    private void addBuyableItem(SkillData data) {

        VisualElement newSkill = buyableItemTemplate.Instantiate();

        // Setting name
        setLabelText(newSkill, data.skillName, "SkillName");

        // Setting Range
        rangeBoxSetter.SetRangeBoxes(newSkill, data);
        
        //Setting bloom
        VisualElement bloomField = newSkill.Query<VisualElement>("BottomSectionBloom");
        bloomField.Add(BloomUIGetter.GetUIElement(data.pattern).Instantiate());

        // Setting Costs
        setLabelText(newSkill, data.shavings.ToString(), "ShavingsCount");
        setLabelText(newSkill, data.chips.ToString(), "ChipsCount");
        setLabelText(newSkill, data.drmKeys.ToString(), "KeysCount");
        setLabelText(newSkill, data.fullz.ToString(), "FullzCount");

        // Setting description
        setLabelText(newSkill, data.description, "SkillDescription");

        // Setup Purchase Button
        Button purchaseButton = newSkill.Query<Button>("PurchaseButton");
        purchaseButton.clicked += () => attemptToBuy(newSkill, data);

        scrollView.Add(newSkill);
    }

    private void setLabelText(VisualElement element, string text, string fieldName) {

        Label label = element.Query<Label>(fieldName);
        label.text = text;
    }
}