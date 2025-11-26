using UnityEngine;

public class SkillCharacterSelect : MonoBehaviour
{

    public SkillData data;

    public RectTransform rectTransform;

    public bool isHommunculus;

    void Start() {

        isHommunculus = false;
    }

    public void SetHommunculus() {

        isHommunculus = true;
    }

    void Update() {

        if (Input.GetKeyDown(KeyCode.Mouse0) && !isHommunculus) {
            
            bool contained = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition);

            if (contained) {
                
                GameObject hommunculus = Instantiate(gameObject);
                hommunculus.transform.SetParent(transform, true);

                hommunculus.GetComponent<SkillCharacterSelect>().SetHommunculus();
                hommunculus.AddComponent<HommunculusSkill>();
                hommunculus.GetComponent<HommunculusSkill>().Setup(data);
            }
        }
    }
}
