using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemData data;

    public virtual void Setup(ItemData dataP) {

        data = dataP;
    }
}
