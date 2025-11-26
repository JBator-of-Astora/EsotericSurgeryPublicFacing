using UnityEngine;
using System;

public class HommunculusSkill : MonoBehaviour
{
    
    private SkillData data;
    
    public static event Action<SkillData> skillDropped; 

    public void Setup(SkillData data) {

        this.data = data;
    }

    void Update() {

        if (!Input.GetKey(KeyCode.Mouse0)) {

            skillDropped?.Invoke(data);
            Destroy(gameObject);
        }

        gameObject.transform.position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0);
    }
}
