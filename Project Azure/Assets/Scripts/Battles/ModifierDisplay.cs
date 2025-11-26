using UnityEngine;
using Modifiers;
using TMPro;

public class ModifierDisplay : MonoBehaviour
{
    
    public TextMeshProUGUI textElement;

    public void Setup(ModifierName name) {

        textElement.text = ModifierSetter.GetModifierAsString(name);
    }
}
