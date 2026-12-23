using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SharpSingleton<T> where T : SharpSingleton<T>, new()
{
    private Dictionary<Type, Action> initializers = new();
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
                //instance.Initialize();
            }
            
            return instance;
        }
    }
    private static T instance;

    // protected virtual UniTaskVoid Initialize()
    // {
    //     return default;
    // }
    protected virtual void Initialize()
    {
        
    }
}
