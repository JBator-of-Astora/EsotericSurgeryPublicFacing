using UnityEngine;
using UnityEngine.UIElements;

public class RangeBoxSetter : MonoBehaviour
{
    
    public VisualTreeAsset rangeBoxFull;
    public VisualTreeAsset rangeBoxEmpty;
    public VisualTreeAsset rangeBoxCasterFull;
    public VisualTreeAsset rangeBoxCasterEmpty;

    public void SetRangeBoxes(VisualElement newSkill, SkillData data) {

        VisualElement rangeField = newSkill.Query<VisualElement>("RangeContainer");

        rangeField.Clear();
        
        if (data.behindRow)
        {

            rangeField.Add(rangeBoxFull.Instantiate());
        }
        else
        {

            rangeField.Add(rangeBoxEmpty.Instantiate());
        }

        if (data.distanceMin == 0) {

            rangeField.Add(rangeBoxCasterFull.Instantiate());
        } else {

            rangeField.Add(rangeBoxCasterEmpty.Instantiate());
        }

        for (int i = 1; i <= 3; i++) {

            if (i >= data.distanceMin && i <= data.distanceMax) {

                rangeField.Add(rangeBoxFull.Instantiate());
            } else {

                rangeField.Add(rangeBoxEmpty.Instantiate());
            }
        }
    }
}
