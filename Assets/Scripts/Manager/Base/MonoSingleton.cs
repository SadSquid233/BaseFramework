using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    public static T Instance => instance;
    private static T instance;

    private void Awake()
    {
        
    }
}
