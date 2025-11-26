using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionController : MonoBehaviour
{
    public List<Transform> slotLocations;
    public List<Image> characterPreviews;                                        
    private List<(PlayerCharacter, int)> team;

    private int currentlyFocusedSlot;

    void Start() {

        team = new List<(PlayerCharacter, int)>();

        for (int i = 0; i < 9; i++) {

            team.Add((null, -1));
        }

        SelectionSlot.slotClicked += slot_clicked;
        currentlyFocusedSlot = -1;

        PutoutButton.sendCharacter += unit_sent;
    }

    private void slot_clicked(int slotNumber) {

        currentlyFocusedSlot = slotNumber;
    }

    private void unit_sent(int heroSlotNum, PlayerCharacter character, Sprite sprite) {

        if (heroSlotNum == -1 || currentlyFocusedSlot == -1) {

            return;
        }

        for (int i = 0; i < team.Count; i++) {

            if (team[i].Item2 == heroSlotNum) {

                team[i] = (null, -1);
                characterPreviews[i].enabled = false;
                break;
            }
        }

        team[currentlyFocusedSlot] = (character, heroSlotNum);
        characterPreviews[currentlyFocusedSlot].enabled = true;
        characterPreviews[currentlyFocusedSlot].sprite = sprite;
    } 
}
