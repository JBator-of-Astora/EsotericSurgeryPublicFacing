using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using ItemTypes;
using Sets;
using Rarities;
using System;

public class ItemSelector : MonoBehaviour
{

    private VisualElement selectorRoot;
    private VisualElement scrollView;
    private VisualElement statContainer;
    private Label setTitle;
    private VisualElement setContainer;

    // Templates
    public VisualTreeAsset statLabel;
    public VisualTreeAsset itemAsset;
    public VisualTreeAsset usedItemAsset;
    public VisualTreeAsset usedByCharacterItemAsset;
    public VisualTreeAsset setDescriptionPane;

    // Misc
    private List<PlayerCharacter> rigs;
    private int rigIndex;
    private ItemType itemType;
    private List<ItemData> items;

    public static event Action equipmentUpdated;

    void Start()
    {

        selectorRoot = this.GetComponent<UIDocument>().rootVisualElement.Query<VisualElement>("ItemSelectWindow");
        selectorRoot.style.display = DisplayStyle.None;

        scrollView = selectorRoot.Query<VisualElement>("ItemScroll");

        Button exitButton = selectorRoot.Query<Button>("ExitButton");
        exitButton.clicked += () => exit_clicked();

        statContainer = selectorRoot.Query<VisualElement>("StatContainer");
        setTitle = selectorRoot.Query<Label>("SetTitle");
        setContainer = selectorRoot.Query<VisualElement>("SetContainer");

        ItemCreator itemCreator = new ItemCreator();
        items = ItemLoader.LoadItems();
    }

    public void OpenSelector(List<PlayerCharacter> rigs, int rigIndex, ItemType itemType)
    {

        this.rigs = rigs;
        this.rigIndex = rigIndex;
        this.itemType = itemType;

        selectorRoot.style.display = DisplayStyle.Flex;
        set_items();
    }

    private void set_items()
    {
      
        scrollView.Clear();

        foreach (ItemData item in items)
        {

            if (item.type == itemType)
            {

                add_item(item);
            }
        }
    }

    private void add_item(ItemData item)
    {
    
        VisualElement visualItem;

        if (rigs[rigIndex].CheckHasItem(item))
        {

            visualItem = usedByCharacterItemAsset.Instantiate();
        }
        else if (check_item_in_any_rig(item))
        {

            visualItem = usedItemAsset.Instantiate();
        }
        else
        {

            visualItem = itemAsset.Instantiate();
        }

        Label nameField = visualItem.Query<Label>("ItemName");
        nameField.text = item.name;

        Label serialNumberField = visualItem.Query<Label>("SerialNumber");
        serialNumberField.text = item.serialNumber;

        Button buttonComponent = visualItem.Query<Button>("SkillButton");
        buttonComponent.clicked += get_item_button_action(item);

        buttonComponent.RegisterCallback<PointerOverEvent, ItemData>(PointerOverHandler, item);

        scrollView.Add(visualItem);
    }

    private System.Action get_item_button_action(ItemData data)
    {

        return () =>
        {

            foreach (PlayerCharacter rig in rigs)
            {

                rig.UnEquipItem(data);
            }

            rigs[rigIndex].EquipItem(data);
            set_items();

            equipmentUpdated?.Invoke();
        };
    }

    private void PointerOverHandler(PointerOverEvent evt, ItemData data)
    {

        show_description(data);
    }

    private void show_description(ItemData data)
    {

        // Stat Container
        statContainer.Clear();

        VisualElement temp = statLabel.Instantiate();
        Label label = temp.Query<Label>("StatLabel");

        data.SetStatText(label);

        statContainer.Add(label);

        // Set Container
        setContainer.Clear();

        ItemSet set = ItemSet.GetItemSet(null, null, null, data.set);
        setTitle.text = set.GetSetNameAsString();
        
        for (int i = 0; i < ItemSet.maxSetCount; i++)
        {

            add_set_info_at_level(data, i, set);
        }
    }

    private void add_set_info_at_level(ItemData data, int level, ItemSet set)
    {

        string description = set.GetDescriptionAtLevel(level);

        if (description == "") return;

        VisualElement newDescriptionPane = setDescriptionPane.Instantiate();

        Label setNum = newDescriptionPane.Query<Label>("SetNumber");
        setNum.text = level.ToString();

        Label setDescription = newDescriptionPane.Query<Label>("SetDescription");
        setDescription.text = description;

        setContainer.Add(newDescriptionPane);
    }

    private bool check_item_in_any_rig(ItemData item)
    {

        for (int i = 0; i < rigs.Count; i++)
        {

            if (rigs[i].CheckHasItem(item))
            {

                return true;
            }
        }

        return false;
    }

    private void exit_clicked()
    {

        selectorRoot.style.display = DisplayStyle.None;
    }
}
