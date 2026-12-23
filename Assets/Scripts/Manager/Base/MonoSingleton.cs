using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[DisallowMultipleComponent]
public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    public static T Instance
    {
        get
        {
            if (instance == null && !singletonMappings.TryGetValue(SelfType, out GameObject _))
            {
                Create();
            }

            return instance;
        }
    }

    private static T instance;
    private static Dictionary<Type, GameObject> singletonMappings = new();
    private static GameObject Prefab => GlobalHandler.Bootstrap.GetPrefab<T>();
    private static Type SelfType => typeof(T);

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
    }

    private static void Create()
    {
        string prefabName = typeof(T).Name;
        GameObject obj = null;
        if (Prefab != null)
        {
            obj = Instantiate(Prefab);
            if (!obj.TryGetComponent(out T component))
            {
                throw new MissingComponentException($"[{prefabName}]没有挂载对应组件");
            }

            if (obj.activeSelf)
            {
                throw new InvalidOperationException($"[{prefabName}]预制体应当是失活的");
            }

            instance = component;
        }
        else
        {
            obj = new();
            obj.SetActive(false);
            instance = obj.AddComponent<T>();
        }

        Bootstrap.AddInitializer<T>(instance.Initialize());
        singletonMappings.Add(SelfType, obj);
        obj.name = prefabName;
        DontDestroyOnLoad(obj);
    }

    protected virtual UniTask Initialize() => UniTask.CompletedTask;
}