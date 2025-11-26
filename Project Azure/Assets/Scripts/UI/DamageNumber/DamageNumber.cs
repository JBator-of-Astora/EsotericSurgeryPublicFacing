using UnityEngine;
using DamageNumberTypes;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public TextMeshPro text;
    
    public void SetText(int damage, DamageNumberType type) {
        
        if (damage < 0) {

            damage = damage * (-1);
        }
        // Hopefully no one sees this beautiful piece of code ;)
        text.text = "" + damage;
        
        switch (type) {
            case DamageNumberType.Normal:
                text.color = Color.white;
                break;
            case DamageNumberType.Critical:
                text.color = Color.magenta;
                break;
            case DamageNumberType.Healing:
                text.color = Color.green;
                break;
        }
    }

    void Update() {

        float alpha = text.color.a;
        
        alpha -= Time.deltaTime * 0.4f;
        
        if (alpha <= 0) {

            Destroy(gameObject);
        }

        text.color = new Color(text.color.r, text.color.g, text.color.b, alpha);
    }
}
