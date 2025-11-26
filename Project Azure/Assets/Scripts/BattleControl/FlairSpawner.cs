using UnityEngine;
using System;
using System.Collections.Generic;
public class FlairSpawner
{

    private List<Slot> heroSlots;
    private List<Slot> enemySlots;

    public FlairSpawner(List<Slot> heroSlots, List<Slot> enemySlots)
    {

        this.heroSlots = heroSlots;
        this.enemySlots = enemySlots;

        FlairSpawner.spawnFlair += SpawnFlair;
    }

    public void SpawnFlair(GameObject flair, int slotNum)
    {

        Debug.Log("Spawning Flair fr fr");
        Transform slot;

        if (slotNum >= 0)
        {

            Debug.Log("Just checking that this is proper");
            slot = heroSlots[slotNum].transform;
        }
        else
        {

            slot = enemySlots[slotNum * (-1) - 1].transform;
        }

        GameObject spawnedFlair = GameObject.Instantiate(flair, slot);
        spawnedFlair.transform.position = new Vector3(slot.position.x, slot.position.y, 0);
    }

    // This just makes code easier
    public static Action<GameObject, int> spawnFlair;
}
