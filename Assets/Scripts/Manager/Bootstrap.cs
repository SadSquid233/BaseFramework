using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] List<GameObject> singletonPrefabs;
    internal static UniTaskCompletionSource OnMonoSingletonsInitialized = new();
    private static List<UniTask> OnSingletonInitialize = new();
    private static List<GameObject> singletons = new();

    private async UniTaskVoid Awake()
    {
        await GlobalHandler.OnCsharpSingletonsInitialized.Task;
        DontDestroyOnLoad(this.gameObject);
        CreateInstances();
        if (OnSingletonInitialize.Any())
        {
            try
            {
                await UniTask.WhenAll(OnSingletonInitialize);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                OnMonoSingletonsInitialized.TrySetException(ex);
                throw;
            }

            foreach (var obj in singletons)
            {
                obj.SetActive(true);
            }
        }

        OnMonoSingletonsInitialized.TrySetResult();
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
        T instance = MonoSingleton<T>.Instance;
        singletons.Add(instance.gameObject);
    }

    internal GameObject GetPrefab<T>() where T : MonoSingleton<T>
    {
        return singletonPrefabs.FirstOrDefault(prefab => prefab.name == typeof(T).Name);
    }

    internal static void AddInitializer<T>(UniTask initializer) where T : MonoSingleton<T>
    {
        OnSingletonInitialize.Add(initializer);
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