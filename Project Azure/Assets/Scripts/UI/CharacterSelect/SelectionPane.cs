using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class SelectionPane : MonoBehaviour
{
    
    private Damageable character;
    public static event Action<int> characterSelected;
    public int paneNum;

    public Image characterIcon;

    private RectTransform rectTransform;

    public TextMeshProUGUI healthPane;
    public TextMeshProUGUI defensePane;
    public TextMeshProUGUI destructionPane;
    public TextMeshProUGUI creationPane;
    public TextMeshProUGUI critPane;
    public TextMeshProUGUI dodgePane;
    public TextMeshProUGUI speedPane;

    void Start() {

        rectTransform = GetComponent<RectTransform>();
    }

    void Update() {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained && Input.GetKeyDown(KeyCode.Mouse0)) {

            characterSelected?.Invoke(paneNum);
        }
    }

    public void SetCharacter(Damageable character) {

        this.character = character;
        characterIcon.sprite = character.icon;
    }

    public void UpdateDisplay() {

        healthPane.text = "" + character.GetMaxHealth();
        defensePane.text = "" + character.GetDefense();
        destructionPane.text = "" + character.GetDestruction();
        creationPane.text = "" + character.GetCreation();
        critPane.text = character.GetCritChance() / 100f + "%";
        dodgePane.text = "" + character.GetDodge();
        speedPane.text = "" + character.GetSpeed();
    }
}
