using UnityEngine;
using System.Collections.Generic;
using Modifiers;
using TMPro;

public class ModifierList : MonoBehaviour
{
    public GameObject modifierDisplayExample;

    public List<GameObject> modifierDisplays;

    public void SetModifierList(List<ModifierName> modifiers) {

        remove_old_modifiers();
        spawn_new_modifiers(modifiers);
    }

    private void spawn_new_modifiers(List<ModifierName> modifiers) {

        for (int i = 0; i < modifiers.Count; i++) {

            GameObject newDisplay = Instantiate(modifierDisplayExample);

            newDisplay.transform.SetParent(transform, true);
            newDisplay.transform.localScale = new Vector3(1, 1, 1);

            newDisplay.GetComponent<ModifierDisplay>().Setup(modifiers[i]);

            modifierDisplays.Add(newDisplay);
        }
    }
    private void remove_old_modifiers() {

        for (int i = 0; i < modifierDisplays.Count; i++) {

            Destroy(modifierDisplays[i]);
        }
    }
}
