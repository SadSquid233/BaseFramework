using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[DisallowMultipleComponent]
public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    private static InitializeStatus initializeStatus;
    private static bool isApplicationQuit;

    public static T Instance
    {
        get
        {
            if (initializeStatus != InitializeStatus.None && initializeStatus != InitializeStatus.Initialized)
            {
                throw new InvalidOperationException("单例未创建成功");
            }

            if (instance == null && !singletonMappings.TryGetValue(SelfType, out GameObject _))
            {
                Create();
                return null;
            }

            return instance;
        }
    }

    private static T instance;
    internal static Dictionary<Type, GameObject> singletonMappings = new();
    private static GameObject Prefab => GlobalHandler.Bootstrap.GetPrefab<T>();
    private static Type SelfType => typeof(T);

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = (T)this;
        initializeStatus = InitializeStatus.Initialized;
    }

    private static void Create()
    {
        string prefabName = typeof(T).Name;
        GameObject obj;
        T reference;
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

            reference = component;
        }
        else
        {
            obj = new();
            obj.SetActive(false);
            reference = obj.AddComponent<T>();
        }

        initializeStatus = InitializeStatus.Loading;
        Bootstrap.AddInitializer<T>(reference.Initialize);
        singletonMappings.Add(SelfType, obj);
        obj.name = prefabName;
        DontDestroyOnLoad(obj);
    }

    protected virtual UniTask Initialize()
    {
        return UniTask.CompletedTask;
    }

    private void OnApplicationQuit()
    {
        isApplicationQuit = true;
    }
}