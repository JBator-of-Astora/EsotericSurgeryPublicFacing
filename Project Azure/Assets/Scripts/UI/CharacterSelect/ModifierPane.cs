using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class ModifierPane : MonoBehaviour
{

    private List<PlayerCharacter> characters;
    private int characterIndex;

    public TextMeshProUGUI healthPane;
    public TextMeshProUGUI defensePane;
    public TextMeshProUGUI destructionPane;
    public TextMeshProUGUI creationPane;
    public TextMeshProUGUI critPane;
    public TextMeshProUGUI dodgePane;
    public TextMeshProUGUI speedPane;
    
    public Image helmetImage;
    public Image chestplateImage;
    public Image gauntletImage;
    public Image greavesImage;
    public Image weaponImage;
    public Image accessoryImage;

    public Button finishedButton;
    
    public Button skillButton;
    public Button itemButton;

    // Where the skill and item buttons are. Prevents you from selecting an item while clicking a button, since they can be under the buttons
    public List<RectTransform> blockedAreas;

    public static event Action finishedModifying;

    public GameObject skillScrollContent;
    public GameObject itemScrollContent;

    public List<SkillSlot> skillSlots;

    void Start() {

        finishedButton.onClick.AddListener(finished_button_pressed);
        skillButton.onClick.AddListener(skill_button_pressed);
        itemButton.onClick.AddListener(item_button_pressed);

        CharacterSelectItem.itemSelected += item_selected;
        SkillSlot.skillEquipped += handle_skill_equip;
    }

    public void SetupModificationPane(List<PlayerCharacter> characters) {

        this.characters = characters;
    }

    public void SetCharacter(int characterIndex) {

        this.characterIndex = characterIndex;

        update_ui();
    }

    private void update_ui() {

        set_ui_stats();
        set_item_sprites();
        set_ui_skills();
    }

    // Possibly generalize this as another object, so stat data can also be shown in character select screen
    private void set_ui_stats() {

        healthPane.text = "" + characters[characterIndex].GetMaxHealth();
        defensePane.text = "" + characters[characterIndex].GetDefense();
        destructionPane.text = "" + characters[characterIndex].GetDestruction();
        creationPane.text = "" + characters[characterIndex].GetCreation();
        critPane.text = "%" + characters[characterIndex].GetCritChance() / 100f;
        dodgePane.text = "" + characters[characterIndex].GetDodge();
        speedPane.text = "" + characters[characterIndex].GetSpeed();
    }

    private void set_item_sprites() {

        List<Sprite> sprites = characters[characterIndex].GetItemSprites();

        helmetImage.sprite = sprites[0];
        chestplateImage.sprite = sprites[1];
        gauntletImage.sprite = sprites[2];
        greavesImage.sprite = sprites[3];
        weaponImage.sprite = sprites[4];
        accessoryImage.sprite = sprites[5];
    }

    private void set_ui_skills() {

        List<SkillData> skills = characters[characterIndex].GetSkills();

        for (int i = 0; i < skillSlots.Count; i++) {

            skillSlots[i].AssignSkill(skills[i]);
        }
    }

    private void finished_button_pressed() {

        gameObject.SetActive(false);
        finishedModifying?.Invoke();
    }

    private void skill_button_pressed() {

        skillScrollContent.SetActive(true);
        itemScrollContent.SetActive(false);
    }

    private void item_button_pressed() {

        skillScrollContent.SetActive(false);
        itemScrollContent.SetActive(true);
    }   

    private bool in_blocked_area() {

        for (int i = 0; i < blockedAreas.Count; i++) {

            if (RectTransformUtility.RectangleContainsScreenPoint(blockedAreas[i], Input.mousePosition)) {

                return true;
            }
        }

        return false;
    }

    private void item_selected(ItemData itemData) {

        if (in_blocked_area()) {

            return;
        }

        for (int i = 0; i < characters.Count; i++) {

            characters[i].UnEquipItem(itemData);
        }

        characters[characterIndex].EquipItem(itemData); 
        update_ui();
    }

    // Will need to add some sort of object for loading restrictions, and check if restrictions are met
    private void handle_skill_equip(SkillData data, int slotNum) {

        for (int i = 0; i < characters.Count; i++) {

            characters[i].UnEquipSkill(data);
        }

        characters[characterIndex].EquipSkill(data, slotNum);
        update_ui();
    }
}