using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.LowLevel;

/// <summary>
/// 用于拉起所有C#单例
/// </summary>
public static class GlobalHandler
{
    internal static Bootstrap Bootstrap { get; private set; }
    internal static readonly UniTaskCompletionSource OnCsharpSingletonsInitialized = new();
    private static readonly List<Func<UniTask>> SingletonInitializers = new();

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
                foreach (var initializer in SingletonInitializers)
                {
                    await initializer.Invoke();
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                OnCsharpSingletonsInitialized.TrySetException(ex);
                throw;
            }
        }

        OnCsharpSingletonsInitialized.TrySetResult();
        await LoadBootstrap();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void LateInitialize()
    {
    }

    private static async UniTask LoadBootstrap()
    {
        // //Legacy
        //   GameObject resource = Resources.Load<GameObject>(nameof(Bootstrap));
        //   GameObject obj = GameObject.Instantiate(resource);

        await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
            nameof(Bootstrap),
            UnityEngine.SceneManagement.LoadSceneMode.Additive
        ).ToUniTask();
        GameObject obj = GameObject.FindAnyObjectByType<Bootstrap>(FindObjectsInactive.Include).gameObject;

        Bootstrap = obj.GetComponent<Bootstrap>();
        obj.name = nameof(Bootstrap);
        obj.SetActive(true);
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
        CreateInstance<EventManager>();
    }

    private static void CreateInstance<T>() where T : CsharpSingleton<T>
    {
        _ = CsharpSingleton<T>.Instance;
    }

    internal static void AddInitializer<T>(Func<UniTask> initializer) where T : CsharpSingleton<T>
    {
        SingletonInitializers.Add(initializer);
    }
}

internal enum InitializeStatus
{
    None,
    Loading,
    Initialized,
    Failed,
}