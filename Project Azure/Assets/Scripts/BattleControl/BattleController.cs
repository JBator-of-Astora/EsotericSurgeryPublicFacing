using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using Modifiers;
using UnityEngine.SceneManagement;

public class BattleController : MonoBehaviour
{   

    private static int NUM_CHARACTERS_ON_TEAM = 4;

    public BattleSceneImports imports;

    public GameObject selectedHighlight;
    public GameObject hoveredHighlight;
    public GameObject hoveredHighlightEnemy;
    public CurrencyContainer currencyContainer;
    public BetweenSceneFlags betweenSceneFlags;

    Damageable[] playerUnits;
    Damageable[] enemyUnits;

    public Transform[] playerPartySlots;
    public Transform[] enemyPartySlots;

    public Transform playerPartyOrigin;
    public Transform enemyPartyOrigin;
    
    public EncounterData encounterData;
    public InitiativeSelector initiativeSelector;

    private List<Damageable> initiativeList;

    private int roundNumber;

    public PlayerControls playerControls;

    public List<Slot> heroSlots;
    public List<Slot> enemySlots;

    private int targetedSkill;

    // For Turn Display
    private int onesPlace;
    private int tensPlace;

    public Animator onesRoller;
    public Animator tensRoller;
    public Animator hundredsRoller;

    // Gives way to speed up animations. Not fully implemented
    public float turnSpeedMultipler = 1.0f;
    private bool waitingToStartTurn = false;

    // Time in seconds before turn starts. Want to give players time to react to the fact that a turn is starting.
    public float timeToWaitForTurn = 1.0f;
    private float currentTimeWaited;

    // Used to notify scripts that someone has changed their slots. First int is old slot, and second int is new slot
    public static Action<int, int> slotChanged;

    // Used to request slot changes from BattleController
    public static Action<int,int> changeSlots;

    private int encounterNum;
    private int numActivations;

    private Battle battleInfo;
    private FlairSpawner flairSpawner;

    void Start()
    {

        flairSpawner = new FlairSpawner(heroSlots, enemySlots);

        Skill.skillFinished += skill_finished;
        changeSlots += swap_slots;

        StateChangeEvents.endTurnStart += finish_starting_turn;

        load_battle();

        numActivations = 0;
        roundNumber = 0;
        encounterNum = 0;
        targetedSkill = -1;

        initiativeList = new List<Damageable>();
        InitiativeSelector.startRound += start_round;

        run_initiative_selector();

        Slot.slotHovered += hover;
        Slot.slotClicked += skill_activation;

        PlayerControls.skillClicked += set_skill_target;

        onesPlace = 0;
        tensPlace = 0;
    }

    void Update()
    {
        
        if (waitingToStartTurn)
        {

            currentTimeWaited += Time.deltaTime;

            if (currentTimeWaited > timeToWaitForTurn)
            {

                waitingToStartTurn = false;
                StatusEffect.startTurn?.Invoke(initiativeList[0]);
            }
        }
    }

    private void load_battle()
    {

        load_units();
        load_modifiers();
    }

    private void load_modifiers() {

        List<ModifierName> modifiers = imports.GetModifiers();

        for (int i = 0; i < modifiers.Count; i++) {
            
            ModifierSetter.SetModifier(modifiers[i], playerUnits, enemyUnits);
        }
    }

    // Called when skill is finished
    private void skill_finished() {

        if (initiativeList.Count > 0)
        {
            
            if (!initiativeList[0].playerCharacter)
            {

                initiativeList.RemoveAt(0);
            }
        }

        check_end_state();

        start_turn();
    }

    private void skill_activation(int slot) {

        if (targetedSkill >= 0)
        {

            PlayerCharacter character = (PlayerCharacter)initiativeList[0];


            if (character.ActivateSkill(slot, character.slot, playerUnits, enemyUnits, heroSlots, enemySlots, targetedSkill - 1))
            {

                numActivations++;

                if (numActivations == character.GetSkillActivations(targetedSkill - 1))
                {

                    targetedSkill = -1;
                    initiativeList.RemoveAt(0);
                    numActivations = 0;
                }
                // start_turn() will be run when skill finished event is ran.
            }
        }
    }

    private void hover(int slot) {
        
        // Slot -10 sent if mouse leaves hover area
        if (slot == -10)
        {

            // Make all invisible
            hoveredHighlight.SetActive(false);
            hoveredHighlightEnemy.SetActive(false);

            for (int i = 0; i < heroSlots.Count; i++)
            {

                heroSlots[i].TurnAllOff();
                enemySlots[i].TurnAllOff();
            }

            return;
        }

        if (targetedSkill == -1) {

            if (slot >= 0) {

                hoveredHighlight.SetActive(true);
                hoveredHighlight.transform.position = new Vector3(playerPartySlots[slot].position.x, playerPartySlots[slot].position.y, 0);
            } else {

                slot = (slot * -1) - 1;
                
                hoveredHighlightEnemy.SetActive(true);
                hoveredHighlightEnemy.transform.position = new Vector3(enemyPartySlots[slot].position.x, enemyPartySlots[slot].position.y, 0);
            }
        } else {

            PlayerCharacter character = (PlayerCharacter) initiativeList[0];
            character.HighlightSkill(slot, character.slot, playerUnits, enemyUnits, heroSlots, enemySlots, targetedSkill - 1);
        }
    }

    private void run_initiative_selector() {

        selectedHighlight.SetActive(false);
        hoveredHighlight.SetActive(false);
        hoveredHighlightEnemy.SetActive(false);
        playerControls.Hide();

        // For 9v9
       // if (roundNumber == 3) roundNumber = 0;

        List<Damageable> playUni = new List<Damageable>();
        List<Damageable> enemUni = new List<Damageable>();


        /* Depreciated code for 9v9

         int startingIndex = roundNumber * 3;
        for (int i = startingIndex; i < (startingIndex + 3); i++) {
            
            playUni.Add(playerUnits[i]);
            enemUni.Add(enemyUnits[i]);
        }
        initiativeSelector.StartInitiave(playUni, enemUni);
        */

        // Still doing it this way, so I don't have to change the old code

        for (int i = 0; i < NUM_CHARACTERS_ON_TEAM; i++) {
        
            playUni.Add(playerUnits[i]);
            enemUni.Add(enemyUnits[i]);

            playUni[i].UpdateTurnSpeed();
            enemUni[i].UpdateTurnSpeed();
        }

        playUni.Sort(new TurnSpeedComparer());
        enemUni.Sort(new TurnSpeedComparer());

        roundNumber++;
        start_round(playUni, enemUni);
    }

    private void check_end_state()
    {

        bool allDead = true;

        for (int i = 0; i < playerUnits.Length; i++)
        {

            if (!playerUnits[i].IsDead())
            {

                allDead = false;
            }
        }

        if (allDead)
        {

            game_over();
        }

        allDead = true;

        for (int i = 0; i < enemyUnits.Length; i++)
        {

            if (!enemyUnits[i].IsDead())
            {

                allDead = false;
            }
        }

        if (allDead)
        {

            advance_to_next_encounter();
        }
    }

    private void game_over()
    {

        SceneManager.LoadScene("Game Over");
    }

    private void advance_to_next_encounter()
    {

        unload_enemy_units();

        encounterNum++;

        if (encounterNum == battleInfo.GetNumEncounters())
        {

            end_battle();
        }

        load_enemy_units(encounterNum);
        run_initiative_selector();
    }

    private void end_battle()
    {

        betweenSceneFlags.battleCompleted = true;
        battleInfo.GiveRewards(currencyContainer);

        SceneManager.LoadScene("HubMenu");
    }

    public void start_turn()
    {

        if (initiativeList.Count == 0)
        {

            run_initiative_selector();
            return;
        }

        if (initiativeList[0].IsDead())
        {

            initiativeList.RemoveAt(0);
            start_turn();
            return;
        }

        selectedHighlight.SetActive(true);
        Transform temp = initiativeList[0].gameObject.transform;
        selectedHighlight.transform.position = new Vector3(temp.position.x, temp.position.y, 0);

        currentTimeWaited = 0.0f;
        waitingToStartTurn = true;
    }

    private void finish_starting_turn()
    {

        if (initiativeList[0].playerCharacter)
        {

            targetedSkill = -1;
            playerControls.Setup((PlayerCharacter)initiativeList[0]);
        }
        else
        {

            Enemy enemy = (Enemy)initiativeList[0];
            enemy.RunTurn(enemy.slot, playerUnits, enemyUnits, heroSlots, enemySlots);
        }
    }

    private void load_units()
    {

        playerUnits = new Damageable[NUM_CHARACTERS_ON_TEAM];
        enemyUnits = new Damageable[NUM_CHARACTERS_ON_TEAM];

        load_player_units();
        load_enemy_units(0);
    }

    private void load_player_units() {

        string path = Application.persistentDataPath + "/battleCharacters";

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(path, FileMode.Open);

        List<ActuallyPersistentCharacterData> characterData = formatter.Deserialize(stream) as List<ActuallyPersistentCharacterData>;

        stream.Close();

        for (int i = 0; i < characterData.Count; i++) {

            GameObject unit = Resources.Load<GameObject>(characterData[i].name);

            unit = Instantiate(unit, playerPartyOrigin);
            unit.transform.position = new Vector3(playerPartySlots[i].position.x, playerPartySlots[i].position.y, 0);

            playerUnits[i] = unit.GetComponent<Damageable>();
            playerUnits[i].slot = i;

            PlayerCharacter temp = (PlayerCharacter) playerUnits[i];

            temp.SetPersistentData(characterData[i], playerUnits, enemyUnits);
        }
    }

    private void load_enemy_units(int stageNum) {

        List<GameObject> enemies = imports.GetEnemiesForStage(stageNum); 

        for (int i = 0; i < enemies.Count; i++) {

            GameObject unit = Instantiate(enemies[i], enemyPartyOrigin);

            unit.transform.position = new Vector3(enemyPartySlots[i].position.x, enemyPartySlots[i].position.y, 0);
            unit.transform.localScale = new Vector3(-1, 1, 1);

            enemyUnits[i] = unit.GetComponent<Damageable>();
            enemyUnits[i].slot = i * (-1) - 1;
        }
    }

    private void unload_enemy_units()
    {

        for (int i = 0; i < enemyUnits.Length; i++)
        {

            Destroy(enemyUnits[i].gameObject);
        }
    }

    private void load_player_unit(int characterNum, List<string> skills)
    {

        GameObject unit = Resources.Load<GameObject>(encounterData.playerCharacters[characterNum]);
        unit = Instantiate(unit, playerPartyOrigin);
        unit.transform.position = new Vector3(playerPartySlots[characterNum].position.x, playerPartySlots[characterNum].position.y, 0);

        playerUnits[characterNum] = unit.GetComponent<Damageable>();
        playerUnits[characterNum].slot = characterNum;

        playerUnits[characterNum].AddSkills(skills);
    }

    private void update_turn_display() {

        onesPlace++;
        onesRoller.SetTrigger("NextNumber");

        if (onesPlace == 10) {

            onesPlace = 0;
            tensPlace++;

            tensRoller.SetTrigger("NextNumber");    

            if (tensPlace == 10) {

                hundredsRoller.SetTrigger("NextNumber");
                tensPlace = 0;
            }
        }
    }
    private void start_round(List<Damageable> playerUnits, List<Damageable> enemyUnits) {
        
        update_turn_display();
        
        int i = 0;
        int j = 0;

        while (i < NUM_CHARACTERS_ON_TEAM || j < NUM_CHARACTERS_ON_TEAM) {
            
            if (i == NUM_CHARACTERS_ON_TEAM) {

                initiativeList.Add(enemyUnits[j]);
                j++;
                continue;
            } 

            if (j == NUM_CHARACTERS_ON_TEAM) {
               
                initiativeList.Add(playerUnits[i]);
                i++;
                continue;
            }

            // Depreciated for old initiative select system
            /*
            // Coinflip to decide who goes first
            if ((playerUnits[i].turnSpeed - 5 * i) == enemyUnits[j].turnSpeed) {

                if (UnityEngine.Random.Range(0,2) == 0) {

                    initiativeList.Add(playerUnits[i]);
                    i++;
                } else {

                    initiativeList.Add(enemyUnits[j]);
                    j++;
                }
            } else if ((playerUnits[i].turnSpeed - 5 * i)> enemyUnits[j].turnSpeed) {

                initiativeList.Add(playerUnits[i]);
                i++;
            } else {

                initiativeList.Add(enemyUnits[j]);
                j++;
            }
            */

            if (playerUnits[i].turnSpeed == enemyUnits[j].turnSpeed) {

                // Coinflip to decide who goes first
                if (UnityEngine.Random.Range(0, 2) == 0) {

                    initiativeList.Add(playerUnits[i]);
                    i++;
                } else {

                    initiativeList.Add(enemyUnits[j]);
                    j++;
                }
            } else  if (playerUnits[i].turnSpeed > enemyUnits[j].turnSpeed) {
                
                initiativeList.Add(playerUnits[i]);
                i++;
            } else {

                initiativeList.Add(enemyUnits[j]);
                j++;
            }
        }
        
        start_turn();
    }

    // I know this code sucks but it works well and I am too lazy :)
    private void set_skill_target(int slot)
    {

        switch (slot)
        {
            case 1:
                SkillOne();
                break;
            case 2:
                SkillTwo();
                break;
            case 3:
                SkillThree();
                break;
            case 4:
                SkillFour();
                break;
            default:
                Debug.LogError(slot + "Invalid Skill to target with");
                break;
        }
    }

    public void SkillOne()
    {

        if (initiativeList[0].playerCharacter)
        {

            if (((PlayerCharacter)initiativeList[0]).SkillOneConditions() && numActivations == 0)
            {

                targetedSkill = 1;
            }
        }
    }

    public void SkillTwo() {

        if (initiativeList[0].playerCharacter) {
            
            if (((PlayerCharacter) initiativeList[0]).SkillTwoConditions() && numActivations == 0) {

                targetedSkill = 2;
            }
        }
    }

    public void SkillThree() {
        if (initiativeList[0].playerCharacter) {
            
            if (((PlayerCharacter) initiativeList[0]).SkillThreeConditions() && numActivations == 0) {
                
                targetedSkill = 3;
            }
        }
    }

    public void SkillFour() {

        if (initiativeList[0].playerCharacter) {
            
            if (((PlayerCharacter) initiativeList[0]).SkillFourConditions() && numActivations == 0) {

                targetedSkill = 4;
            }
        }
    }

    private void swap_slots(int slot1, int slot2) {

        if (slot1 >= 0) {

            Damageable temp = playerUnits[slot1];

            if (slot2 >= 0) {

                playerUnits[slot1] = playerUnits[slot2];
                playerUnits[slot1].slot = slot1;
                playerUnits[slot1].transform.position =  new Vector3(playerPartySlots[slot1].position.x, playerPartySlots[slot1].position.y, 0);

                playerUnits[slot2] = temp;
                playerUnits[slot2].slot = slot2;
                playerUnits[slot2].transform.position = new Vector3(playerPartySlots[slot2].position.x, playerPartySlots[slot2].position.y, 0);
            } else {

                Debug.LogError("Tried to swap enemy character with player character at slots " + slot1 + " " + slot2);
            }
        } else {

            if (slot2 >= 0) {

                Debug.LogError("Tried to swap enemy character with player character at slots " + slot1 + " " + slot2);
            } else {
                
                // Slots translated to enemy coordinates
                int slot1T = slot1 * (-1) - 1;
                int slot2T = slot2 * (-1) - 1;

                Damageable temp = enemyUnits[slot1T];

                enemyUnits[slot1T] = enemyUnits[slot2T];
                enemyUnits[slot1T].slot = slot1;
                enemyUnits[slot1T].transform.position = new Vector3(enemyPartySlots[slot1T].position.x, enemyPartySlots[slot1T].position.y, 0);

                enemyUnits[slot2T] = temp;
                enemyUnits[slot2T].slot = slot2;
                enemyUnits[slot2T].transform.position = new Vector3(enemyPartySlots[slot2T].position.x, enemyPartySlots[slot2T].position.y, 0);
            }
        }
    }
}