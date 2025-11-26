using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StatusTypes;
using UnitTypes;
using DamageNumberTypes;

public class Damageable : MonoBehaviour
{

    public string name;
    public Sprite icon;

    public List<Skill> skills;

    public List<UnitType> unitTypes;
    public int slot;
    public bool playerCharacter;
    public StatSheet baseStats;

    protected int maxHealth;
    protected int currentHealth;

    public int destruction;
    public int creation;
    public int speed;
    public int defense;
    public int crit;
    public int dodge;

    public int maxEnergy;
    private int currentEnergy;

    public int turnSpeed;

    public Healthbar healthbar;
    public Healthbar energybar;
    public StatusEffectHolder statusEffectHolder;
    public DamageNumberGenerator damageNumberGenerator;

    public Animator animator;

    // Use awake so setup done before battle controller uses this code
    public void Awake()
    {
        set_skills();
        setup_stats();

        currentEnergy = 0;
        maxEnergy = 200;
    }

    protected void setup_stats()
    {

        // Will need to implement items manipulating stats.
        maxHealth = baseStats.health;
        currentHealth = baseStats.health;

        destruction = baseStats.destruction;
        creation = baseStats.creation;
        speed = baseStats.speed;
        defense = baseStats.defense;
        crit = baseStats.crit;
        dodge = baseStats.dodge;
    }

    public void TakeDamage(int damage)
    {

        if (IsDead())
        {

            return;
        }

        if (damage > 0)
        {


            damage = ApplyDefense(damage);

            if (damage <= 0)
            {

                damage = 1;
            }

            StatusEffect.damageTaken?.Invoke(gameObject.GetInstanceID(), damage);
        }

        make_damage_number(damage, false);

        currentHealth -= damage;

        if (currentHealth > maxHealth)
        {

            currentHealth = maxHealth;
        }
        else if (currentHealth < 0)
        {

            currentHealth = 0;
        }

        healthbar.ChangeHealthFill(currentHealth, maxHealth);
    }

    public void TakePercentageDamage(float percentDamage)
    {

        int damage = (int)((percentDamage / 100f) * ((float)maxHealth));

        damage = ApplyDefense(damage);

        if (damage <= 0)
        {

            damage = 1;
        }

        StatusEffect.damageTaken?.Invoke(gameObject.GetInstanceID(), damage);

        make_damage_number(damage, false);
        currentHealth -= damage;
        healthbar.ChangeHealthFill(currentHealth, maxHealth);
    }

    public void TakePercentageDamage(float percentDamage, float additionalBuff)
    {

        int damage = (int)((percentDamage / 100f) * ((float)maxHealth));

        damage = (int)((float)damage + (float)damage * additionalBuff);
        damage = ApplyDefense(damage);

        if (damage <= 0)
        {

            damage = 1;
        }

        StatusEffect.damageTaken?.Invoke(gameObject.GetInstanceID(), damage);

        make_damage_number(damage, false);
        currentHealth -= damage;
        healthbar.ChangeHealthFill(currentHealth, maxHealth);
    }

    private void make_damage_number(int damage, bool isCrit)
    {

        if (damage < 0)
        {

            damageNumberGenerator.SpawnDamageNumber(damage, DamageNumberType.Healing);
        }
        else if (isCrit)
        {

            damageNumberGenerator.SpawnDamageNumber(damage, DamageNumberType.Critical);
        }
        else
        {

            damageNumberGenerator.SpawnDamageNumber(damage, DamageNumberType.Normal);
        }
    }

    public int ApplyDefense(int damage)
    {

        int tempDefense = statusEffectHolder.ApplyDefenseModifications(defense);

        return (int)((float)damage * (100f / (100f + (float)tempDefense)));
    }

    public int GetCurrentEnergy()
    {

        return currentEnergy;
    }

    public void ChangeEnergy(int energyChange)
    {

        currentEnergy += energyChange;

        if (currentEnergy > 200)
        {

            currentEnergy = 200;
        }

        if (energyChange > 0)
        {

            StatusEffect.energyGained?.Invoke(gameObject.GetInstanceID(), energyChange);
        }

        energybar.ChangeHealthFill(currentEnergy, maxEnergy);
    }

    public void ApplyEffect(string name)
    {

        statusEffectHolder.AddEffect(name);
    }

    public void ApplyEffect(string name, List<int> scalings)
    {

        statusEffectHolder.AddEffect(name, scalings);
    }

    public void ApplyEffect(string name, int scaling)
    {

        statusEffectHolder.AddEffect(name, scaling);
    }

    public void Cleanse()
    {

        statusEffectHolder.CleanseEffects();
    }

    public void CleanseWithTypes(List<StatusType> types)
    {

        statusEffectHolder.CleanseWithTypes(types);
    }

    public List<StatusEffect> GetStatusEffects()
    {

        return statusEffectHolder.GetStatusEffects();
    }

    public int TurnsOnEffect(string effect)
    {

        return statusEffectHolder.TurnsOnEffect(effect);
    }

    public StatusEffect GetStatusEffect(string effect)
    {

        return statusEffectHolder.GetStatusEffect(effect);
    }


    public void UpdateTurnSpeed()
    {

        turnSpeed = speed + Random.Range(0, 8);
    }

    // Can use this to set up selecting skills if skills are made to be monobehaviour
    // scripts attached to objects.
    protected virtual void set_skills()
    {

    }

    // Depreciated but some older code still uses it
    public virtual int GetAttack()
    {

        return destruction;
    }

    // Not depreciated

    public int GetDestruction()
    {

        return destruction;
    }

    public int GetCreation()
    {

        return creation;
    }

    public int GetMaxHealth()
    {

        return maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMissingHealth()
    {
        return maxHealth - currentHealth;
    }

    public int GetDefense()
    {

        return defense;
    }

    public int GetDodge()
    {

        return dodge;
    }

    public int GetCritChance()
    {

        return crit;
    }

    public int GetSpeed()
    {

        return speed;
    }

    public bool IsDead()
    {

        if (currentHealth <= 0)
        {

            return true;
        }

        return false;
    }

    public int GetRelationshipStatus()
    {

        return statusEffectHolder.RelationshipValue();
    }

    public int GetInfluence()
    {

        return statusEffectHolder.GetNumRelationships();
    }

    public int GetClout()
    {

        return statusEffectHolder.GetNumPositiveRelationships();
    }

    public int GetInfamy()
    {

        return statusEffectHolder.GetNumNegativeRelationships();
    }

    public void AddRelationship(string name, int relatedID)
    {

        statusEffectHolder.AddRelationship(name, relatedID);
    }

    public bool HasEffect(string effect)
    {

        return statusEffectHolder.HasEffect(effect);
    }

    public void AddSkills(List<string> skillNames)
    {

        skills = new List<Skill>();

        for (int i = 0; i < skillNames.Count; i++)
        {

            GameObject skill = Resources.Load<GameObject>(skillNames[i]);
            skills.Add(skill.GetComponent<Skill>());
        }
    }

    public bool InHealthRange(float min, float max)
    {

        float percentage = (float)currentHealth / (float)maxHealth;

        if (percentage >= min && percentage <= max)
        {

            return true;
        }

        return false;
    }

    // Depreciated Interface
    public Skill GetSkill(int index)
    {

        if (index >= skills.Count)
        {

            return null;
        }

        return skills[index];
    }
}
