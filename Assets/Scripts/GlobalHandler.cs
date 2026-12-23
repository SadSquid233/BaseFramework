using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.LowLevel;

public static class GlobalHandler
{
    internal static Bootstrap Bootstrap { get; private set; }
    internal static readonly UniTaskCompletionSource OnCsharpSingletonsInitialized = new();
    private static readonly List<UniTask> SingletonInitializers = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void EarlyInitialize()
    {
        var playerLoop = PlayerLoop.GetCurrentPlayerLoop();
        PlayerLoopHelper.Initialize(ref playerLoop);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static async UniTaskVoid GlobalInitialize()
    {
        CreateInstances();
        if (SingletonInitializers.Any())
        {
            try
            {
                await UniTask.WhenAll(SingletonInitializers);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                OnCsharpSingletonsInitialized.TrySetException(ex);
                throw;
            }
        }

        OnCsharpSingletonsInitialized.TrySetResult();
        GameObject resource = Resources.Load<GameObject>(nameof(Bootstrap));
        GameObject obj = GameObject.Instantiate(resource);
        obj.name = nameof(Bootstrap);
        Bootstrap = obj.GetComponent<Bootstrap>();
        obj.SetActive(true);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void LateInitialize()
    {
    }

    /// <summary>
    /// 创建C#单例
    /// </summary>
    private static void CreateInstances()
    {
        CreateInstance<DataManager>();
        CreateInstance<ResourceManager>();
        CreateInstance<CounterManager>();
        CreateInstance<SceneManager>();
        CreateInstance<UiManager>();
        CreateInstance<PoolManager>();
    }

    private static void CreateInstance<T>() where T : CsharpSingleton<T>
    {
        _ = CsharpSingleton<T>.Instance;
    }

    internal static void AddInitializer<T>(UniTask initializer) where T : CsharpSingleton<T>
    {
        SingletonInitializers.Add(initializer);
    }
}