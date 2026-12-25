using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 用于拉起所有MonoBehaviour单例
/// </summary>
public class Bootstrap : MonoBehaviour
{
    public static UniTask OnMonoSingletonsInitialized => InitMonoSingletonsCompletionSource.Task;
    [SerializeField] private List<GameObject> singletonPrefabs;
    private static readonly UniTaskCompletionSource InitMonoSingletonsCompletionSource = new();
    private static List<Func<UniTask>> SingletonInitializers = new();
    private static List<GameObject> singletons = new();

    private async UniTaskVoid Awake()
    {
        await GlobalHandler.OnCsharpSingletonsInitialized.Task;
        DontDestroyOnLoad(this.gameObject);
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
                InitMonoSingletonsCompletionSource.TrySetException(ex);
                throw;
            }

            foreach (var obj in singletons)
            {
                obj.SetActive(true);
            }
        }

        InitMonoSingletonsCompletionSource.TrySetResult();
        await GameManager.Instance.InitGame();
    }

    /// <summary>
    /// 创建MonoBehaviour单例
    /// </summary>
    private void CreateInstances()
    {
        CreateInstance<SoundManager>();
        CreateInstance<CoroutineManager>();
        CreateInstance<TimerManager>();
        CreateInstance<GameManager>();
    }

    private void CreateInstance<T>() where T : MonoSingleton<T>
    {
        Type type = typeof(T);
        _ = MonoSingleton<T>.Instance;
        GameObject obj = MonoSingleton<T>.singletonMappings[type];
        singletons.Add(obj);
    }

    internal GameObject GetPrefab<T>() where T : MonoSingleton<T>
    {
        return singletonPrefabs.FirstOrDefault(prefab => prefab.name == typeof(T).Name);
    }

    internal static void AddInitializer<T>(Func<UniTask> initializer) where T : MonoSingleton<T>
    {
        SingletonInitializers.Add(initializer);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        HashSet<GameObject> objs = new();
        for (int i = 0; i < singletonPrefabs.Count; i++)
        {
            GameObject prefab = singletonPrefabs[i];
            if (!objs.Add(prefab))
            {
                singletonPrefabs.Remove(prefab);
                i--;
            }
        }
    }
#endif
}