using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class InitiativeSelector : MonoBehaviour
{

    public static event Action<List<Damageable>, List<Damageable>> startRound;

    public Transform[] heroSlots;
    public Transform[] enemySlots;

    public TextMeshProUGUI[] speedTextHero;
    public TextMeshProUGUI[] speedTextEnemy;

    public GameObject backButton;
    public GameObject exitButton;

    public GameObject background;
    public GameObject draggablePrefab;

    private List<Damageable> playerUnits;
    private List<Damageable> enemyUnits;
    private List<DraggableCharacter> draggable;

    public Transform heroField;
    public Transform enemyField;

    public int hitBoxSize;

    private List<GameObject> draggableElement;

    public void StartInitiave(List<Damageable> newPlayerUnits, List<Damageable> newEnemyUnits) {

        for (int i = 0; i < draggableElement.Count; i++) {

            Destroy(draggableElement[i]);
        }

        draggableElement.Clear();

        playerUnits = newPlayerUnits;
        enemyUnits = newEnemyUnits;
        draggable.Clear();

        exitButton.SetActive(true);
        backButton.SetActive(false);
        background.SetActive(true);

        for (int i = 0; i < 3; i++) {

            playerUnits[i].UpdateTurnSpeed();
            enemyUnits[i].UpdateTurnSpeed();
        }

        playerUnits.Sort((x,y) => (x.turnSpeed < y.turnSpeed) ? 1:0);
        enemyUnits.Sort((x,y) => (x.turnSpeed < y.turnSpeed) ? 1:0);

        for (int i = 0; i < 3; i++) {

            speedTextHero[i].text = (playerUnits[i].turnSpeed - 5 * i).ToString();
            speedTextEnemy[i].text = enemyUnits[i].turnSpeed.ToString();

            GameObject unit = Instantiate(draggablePrefab, heroField);
            draggableElement.Add(unit);
            unit.transform.position = new Vector3(heroSlots[i].position.x, heroSlots[i].position.y, 0);

            GameObject temp = playerUnits[i].gameObject;
            unit.GetComponent<Image>().sprite = temp.GetComponent<Image>().sprite;
            
            DraggableCharacter draggableCharacter = unit.GetComponent<DraggableCharacter>();
            draggableCharacter.enabled = true;
            draggableCharacter.slotNumber = i;
            draggable.Add(draggableCharacter);

            unit.GetComponent<DraggableCharacter>().enabled = true;

            unit = Instantiate(draggablePrefab, enemyField);
            draggableElement.Add(unit);
            unit.transform.position = new Vector3(enemySlots[i].position.x, enemySlots[i].position.y, 0);

            temp = enemyUnits[i].gameObject;
            unit.GetComponent<Image>().sprite = temp.GetComponent<Image>().sprite;
            unit.GetComponent<DraggableCharacter>().enabled = false;
            
            unit.transform.localScale = new Vector3(-1,1,1);
        }
    }

    public void ExitButton() {

        backButton.SetActive(true);
        exitButton.SetActive(false);
        background.SetActive(false);
    }

    public void BackButton() {
         
        backButton.SetActive(false);
        exitButton.SetActive(true);
        background.SetActive(true);
    }

    void Start() {

        DraggableCharacter.dragEnded += drag_ended;

        draggable = new List<DraggableCharacter>();
        draggableElement = new List<GameObject>();
    }

    private void drag_ended(Transform dragTransform, int slotNumber) {

        DraggableCharacter dragged = draggable[slotNumber];

        int slotHovered = -1;

        for (int i = 0; i < 3; i++) {

            float dragX = dragTransform.position.x;
            float dragY = dragTransform.position.y;

            float slotX = heroSlots[i].position.x;
            float slotY = heroSlots[i].position.y;

            if (dragX > (slotX - hitBoxSize) && dragX < (slotX + hitBoxSize) && dragY > (slotY - hitBoxSize) && dragY < (slotY + hitBoxSize)) {

                slotHovered = i;
                break;
            }
        }

        if (slotHovered == -1 || slotNumber == slotHovered) {

            dragged.gameObject.transform.position = new Vector3(heroSlots[slotNumber].position.x, heroSlots[slotNumber].position.y, 0);
        } else {

            DraggableCharacter temp = draggable[slotNumber];
            draggable[slotNumber] = draggable[slotHovered];
            draggable[slotHovered] = temp;

            draggable[slotNumber].slotNumber = slotNumber;
            draggable[slotHovered].slotNumber = slotHovered;

            draggable[slotNumber].gameObject.transform.position = new Vector3(heroSlots[slotNumber].position.x, heroSlots[slotNumber].position.y, 0);
            draggable[slotHovered].gameObject.transform.position = new Vector3(heroSlots[slotHovered].position.x, heroSlots[slotHovered].position.y, 0);

            Damageable temp2 = playerUnits[slotNumber];
            playerUnits[slotNumber] = playerUnits[slotHovered];
            playerUnits[slotHovered] = temp2;

            speedTextHero[slotNumber].text = (playerUnits[slotNumber].turnSpeed - (slotNumber * 5)).ToString();
            speedTextHero[slotHovered].text = (playerUnits[slotHovered]. turnSpeed - (slotHovered * 5)).ToString();
        }
    }

    public void StartRound() {
        
        background.SetActive(false);
        backButton.SetActive(false);
        exitButton.SetActive(false);
        
        startRound?.Invoke(playerUnits, enemyUnits);
    }
}
