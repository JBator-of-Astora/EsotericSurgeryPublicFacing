using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

public class SkillSlot : MonoBehaviour
{
    
    public int slotNum;
    public RectTransform rectTransform;
    public static event Action<SkillData, int> skillEquipped;

    public Image image;
    public TextMeshProUGUI text;

    void Start() {

        HommunculusSkill.skillDropped += on_skill_drop;
    }

    // Don't Assign Immediately, because there need to be additional checks whether the skill is legit
    public void AssignSkill(SkillData data) {

        // Skills could not be assigned yet
        if (data != null) {

            image.sprite = data.sprite;
            text.text = data.name;
        } else {

            image.sprite = null;
            text.text = "";
        }
    }

    private void on_skill_drop(SkillData data) {

        bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

        if (contained) {

            skillEquipped?.Invoke(data, slotNum);
        }
    }
}
