using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UniTaskVoid = Cysharp.Threading.Tasks.UniTaskVoid;

public class GlobalHandler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static async UniTaskVoid GlobalInitialize()
    {
        // GameObject resource = (GameObject)await Resources.LoadAsync<GameObject>("BootstrapManager").ToUniTask();
        // GameObject obj = GameObject.Instantiate(resource);
        // obj.name = "BootstrapManager";
        CreateInstances();
    }

    private static void CreateInstances()
    {
        _ = DataManager.Instance;
    }

    private static void CreateInstanceWithPrefab<T>() where T : MonoSingleton<T>
    {
        
    }
}

[CreateAssetMenu()]
public class SingletonMappings : ScriptableObject
{
    [SerializeField] public List<SingletonMapping> Mappings;
}

[Serializable]
public class SingletonMapping
{
    public string Name => Prefab.name;
    public GameObject Prefab;
}
