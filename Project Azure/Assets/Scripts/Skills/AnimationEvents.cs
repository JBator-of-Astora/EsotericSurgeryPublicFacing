using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AnimationEvents : MonoBehaviour
{

    public static event Action<int> animationEvent;

    public void AnimationEvent(int id) {

        animationEvent?.Invoke(id);
    }    
}
