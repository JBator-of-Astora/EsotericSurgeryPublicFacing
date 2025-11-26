using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EncounterDisplay : MonoBehaviour
{
    
    /* <- Player Units This Way
        Enemy1 Enemy3
        Enemy2 Enemy4
    */
    public List<Image> enemies;

    public void SetUI(Encounter encounter) {

        for (int i = 0; i < enemies.Count; i++) {

            enemies[i].sprite = get_sprite(encounter.enemies[i]);
        }
    }

    private Sprite get_sprite(GameObject enemy) {

        return enemy.GetComponent<Damageable>().icon;
    }
}
