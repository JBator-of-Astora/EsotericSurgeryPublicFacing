using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StatusTypes;

public class StatusEffectHolder : MonoBehaviour
{

    private List<StatusEffect> statusEffects;
    public Damageable owner;
    private int ownerID;

    // Negative one marks that an event is currently not active and this script should ignore those events
    private int currentEffect = -1;

    // Awake() used so the holder is created before enemy turn if enemy goes first
    void Awake()
    {

        statusEffects = new List<StatusEffect>();
        ownerID = owner.gameObject.GetInstanceID();

        StatusEffect.startTurn += StartTurn;
        StateChangeEvents.nextTurnStart += NextStartTurn;
    }

    public List<StatusEffect> GetStatusEffects()
    {

        return statusEffects;
    }

    public void CleanseEffects()
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (!statusEffects[i].HasType(StatusType.Uncleansable))
            {

                Destroy(statusEffects[i].gameObject);
                statusEffects.RemoveAt(i);

                // Scuffed but low amount of debuffs typically on a character make more complex algorithms with more base overhead worse
                i = 0;
            }
        }
    }

    public void CleanseWithTypes(List<StatusType> types)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            bool hasType = true;
            for (int j = 0; j < types.Count; j++)
            {

                if (!statusEffects[i].HasType(types[j]))
                {

                    hasType = false;
                    break;
                }
            }

            if (hasType)
            {

                Destroy(statusEffects[i].gameObject);
                statusEffects.RemoveAt(i);
            }
        }
    }

    public void CleaseWithName(string name)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name)
            {

                Destroy(statusEffects[i].gameObject);
                statusEffects.RemoveAt(i);

                i = 0;
            }
        }
    }

    public void AddEffect(string name)
    {

        if (owner.IsDead())
        {

            return;
        }

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name && statusEffects[i].stacks)
            {

                statusEffects[i].Reapply();
                return;
            }
        }

        GameObject newStatus = Instantiate(Resources.Load<GameObject>(name));
        newStatus.transform.SetParent(transform, true);
        newStatus.transform.localScale = new Vector3(1, 1, 1);

        statusEffects.Add(newStatus.GetComponent<StatusEffect>());
        statusEffects[statusEffects.Count - 1].statusEffectHolder = this;
        statusEffects[statusEffects.Count - 1].owner = owner;
    }

    public void AddEffect(string name, int scaling)
    {

        if (owner.IsDead())
        {

            return;
        }

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name && statusEffects[i].stacks)
            {

                statusEffects[i].Reapply();
                statusEffects[i].SetScaling(scaling);
                return;
            }
        }

        GameObject newStatus = Instantiate(Resources.Load<GameObject>(name));
        newStatus.transform.SetParent(transform, true);
        newStatus.transform.localScale = new Vector3(1, 1, 1);

        statusEffects.Add(newStatus.GetComponent<StatusEffect>());
        statusEffects[statusEffects.Count - 1].statusEffectHolder = this;

        statusEffects[statusEffects.Count - 1].SetScaling(scaling);
        statusEffects[statusEffects.Count - 1].owner = owner;
    }

    public void AddEffect(string name, List<int> scalings)
    {

        if (owner.IsDead())
        {

            return;
        }

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name && statusEffects[i].stacks)
            {

                statusEffects[i].Reapply(scalings);
                statusEffects[i].SetScaling(scalings);
                return;
            }
        }

        GameObject newStatus = Instantiate(Resources.Load<GameObject>(name));
        newStatus.transform.SetParent(transform, true);

        statusEffects.Add(newStatus.GetComponent<StatusEffect>());
        statusEffects[statusEffects.Count - 1].statusEffectHolder = this;
        statusEffects[statusEffects.Count - 1].owner = owner;

        statusEffects[statusEffects.Count - 1].SetScaling(scalings);
    }

    // Need to override turn set for some relationships
    public void AddRelationship(string name, int relatedID)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name && statusEffects[i].GetConnectionNumber() == relatedID)
            {

                statusEffects[i].Reapply();
                return;
            }
        }


        GameObject newStatus = Instantiate(Resources.Load<GameObject>(name));
        newStatus.transform.SetParent(transform, true);

        statusEffects.Add(newStatus.GetComponent<StatusEffect>());

        statusEffects[statusEffects.Count - 1].statusEffectHolder = this;

        statusEffects[statusEffects.Count - 1].SetConnection(relatedID);
        statusEffects[statusEffects.Count - 1].owner = owner;

        // Relationships start with 4 turns rather than 2
        statusEffects[statusEffects.Count - 1].Reapply();
    }

    public void FinishEffect(string name)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == name && statusEffects[i].GetTurns() == 0)
            {

                Destroy(statusEffects[i].gameObject);
                statusEffects.RemoveAt(i);
            }
        }
    }

    public bool HasEffect(string effect)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == effect)
            {

                return true;
            }
        }

        return false;
    }

    public int TurnsOnEffect(string effect)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == effect)
            {

                return statusEffects[i].GetTurns();
            }
        }

        return 0;
    }

    public int GetNumRelationships()
    {

        int relationships = 0;

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].HasType(StatusType.PositiveRelationship) || statusEffects[i].HasType(StatusType.NegativeRelationship))
            {

                relationships++;
            }
        }

        return relationships;
    }

    public int GetNumNegativeRelationships()
    {

        int relationships = 0;

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].HasType(StatusType.NegativeRelationship))
            {

                relationships++;
            }
        }

        return relationships;
    }

    public int GetNumPositiveRelationships()
    {

        int relationships = 0;

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].HasType(StatusType.PositiveRelationship))
            {

                relationships++;
            }
        }

        return relationships;
    }

    public StatusEffect GetStatusEffect(string effect)
    {

        for (int i = 0; i < statusEffects.Count; i++)
        {

            if (statusEffects[i].GetName() == effect)
            {

                return statusEffects[i];
            }
        }

        return null;
    }

    // Returns 1 if there are more positive relationships than negative ones
    // Returns 0 if they are equal
    // Returns -1 if there are more negative relationships
    public int RelationshipValue()
    {

        int positiveRelationships = GetNumPositiveRelationships();
        int negativeRelationships = GetNumNegativeRelationships();

        if (positiveRelationships > negativeRelationships)
        {

            return 1;
        }
        else if (negativeRelationships > positiveRelationships)
        {

            return -1;
        }

        return 0;
    }

    public int ApplyDefenseModifications(int defense)
    {

        if (HasEffect("DefenseUp"))
        {

            defense = (int)((float)defense * 1.25f);
        }

        return defense;
    }

    public void StartTurn(Damageable starter)
    {

        if (starter.gameObject.GetInstanceID() != ownerID) return;

        currentEffect = -1;

        if (0 == statusEffects.Count)
        {

            StateChangeEvents.endTurnStart?.Invoke();
        }
        else
        {

            currentEffect++;
            statusEffects[currentEffect].StartTurn();
        }
    }

    public void NextStartTurn()
    {

        if (currentEffect == -1) return;

        currentEffect++;

        if (currentEffect == statusEffects.Count)
        {

            Debug.Log(statusEffects.Count);
            currentEffect = -1;
            StateChangeEvents.endTurnStart?.Invoke();
        } else
        {

            Debug.Log(statusEffects.Count);
            statusEffects[currentEffect].StartTurn();
        }
    }
}
