using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using StatusTypes;
using UnityEngine.UI;

public class StatusEffect : MonoBehaviour
{
    // For relationship mechanic
    protected int connectedID;
    private bool active = false;

    public TextMeshProUGUI numberElement;
    protected int turns;
    public StatusEffectDescription description;

    // Sometimes you need to get what other status effects are on object
    public StatusEffectHolder statusEffectHolder;
    public int scaling;
    public bool stacks = true;
    public Damageable owner;
    // Not required for every status effect
    public List<GameObject> flairs;

    public List<int> scalings;

    private Image icon;

    // Container for additional information a class may need
    protected int additional1 = -1;

    // Make sure to only define things here that apply to every status effect. Things like turn amount and settting text will have to be done separately.
    public void Start()
    {

        SkillFlair.endFlair += finished_flair;
    }

    public void Awake()
    {
        
        icon = GetComponent<Image>();
    }

    public bool HasType(StatusType statusType)
    {

        return description.HasType(statusType);
    }

    public void SetScaling(int scaling) {

        this.scaling = scaling;
    }

    public void SetScaling(List<int> scalings) {

        this.scalings = scalings;
    }

    public string GetName() {

        return description.name;
    }

    public virtual void Reapply() {

        turns += 2;
        numberElement.text = turns.ToString();
    }

    public virtual void Reapply(List<int> scalings) {

        this.scalings = scalings;

        turns += 2;
        numberElement.text = turns.ToString();
    }

    public virtual void Reapply(int scaling) {

        this.scalings = scalings;

        turns += 2;
        numberElement.text = turns.ToString();
    }

    public int GetTurns() {

        return turns;
    }

    public void SetConnection(int relatedID) {

        connectedID = relatedID;
    }

    public int GetConnectionNumber() {

        return connectedID;
    }

    // Define series of events that can effect the Status Effect

    public virtual void StartTurn()
    {

        animate_effect();
    }

    public virtual void DamageTaken()
    {
        
    }

    public virtual void animate_effect()
    {
        
        if (flairs.Count == 0)
        {

            active = true;
            finished_flair("");
        }
        else
        {

            start_highlighting_effect();
        }
    }

    // OPTIMIZATION POSSIBLE
    // Checking update every frame for every status effect could slow down execution

    private static float totalWaitTime = 2f;
    private static float maximumValue = 100f;
    private float currentTime;
    private float H, S, V;
    private bool doingHighlight = false;

    private void start_highlighting_effect()
    {

        currentTime = 0f;

        Color.RGBToHSV(icon.color, out H, out S, out V);
        doingHighlight = true;
    }

    void Update()
    {

        if (doingHighlight)
        {

            if (currentTime < totalWaitTime)
            {

                V = (currentTime / totalWaitTime) * maximumValue;
                icon.color = Color.HSVToRGB(H, S, V);

                currentTime += Time.deltaTime;
            }
            else
            {

                icon.color = Color.HSVToRGB(H, S, maximumValue);
                doingHighlight = false;

                active = true;
                FlairSpawner.spawnFlair?.Invoke(flairs[0], owner.slot);
            }
        }
    }

    public virtual void DoFinishedFlairStuff() { }

    private void finished_flair(string name)
    {

        if (active)
        {

            DoFinishedFlairStuff();

            active = false;
            StateChangeEvents.nextTurnStart?.Invoke();
        }
    }

    // Called in BattleController and caught by StatusEffectHolder
    public static Action<Damageable> startTurn;

    // Relationship Ends
    public static Action<int, int, string> relationshipEnd;
    
    // Variable is the ID of the unit who took damage.Second variable is the amount taken
    public static Action<int, int> damageTaken;

    // Variable is the ID of the unit who gained resource
    public static Action<int, int> energyGained;
}