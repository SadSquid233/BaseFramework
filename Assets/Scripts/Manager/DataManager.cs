using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class DataManager : SharpSingleton<DataManager>
{
    private Dictionary<string, object> caches = new();


    public void SaveNonpersistent(string key, object obj, bool isOverwrite = false)
    {
        if (caches.ContainsKey(key))
        {
            if (!isOverwrite)
            {
                caches[key] = obj;
            }
            else
            {
                Debug.LogWarning($"[DataManager] {key} already exists!");
            }
        }
        else
        {
            caches[key] = obj;
        }
    }

    public T LoadNonpersistent<T>(string key)
    {
        T result = default;
        if (caches.TryGetValue(key, out object obj))
        {
            if (obj is T t)
            {
                result = t;
            }
            else
            {
                Debug.LogWarning($"[DataManager] {key} has an invalid cast!");
            }
        }
        else
        {
            Debug.LogWarning($"[DataManager] {key} does not exist!");
        }

        return result;
    }

    public async UniTaskVoid SavePersistent<T>(string key, T obj)
    {
    }

    public async UniTask<T> LoadPersistent<T>(string key)
    {
        return default;
    }

    public void GetReadOnlyDatas()
    {
    }
}

public interface ISerializer
{
}

public class JsonSerializer : ISerializer
{
}

public class XmlSerializer : ISerializer
{
}

public class Base64Serializer : ISerializer
{
}

public class ByteSerializer : ISerializer
{
}

public class ProtoBufSerializer : ISerializer
{
}

public interface IEncryptor
{
}

public class XorEncryptor : IEncryptor
{
}

public class AesEncryptor : IEncryptor
{
}

public interface IStorager
{
}

public class LocalStorager : IStorager
{
}

public class UosStorager : IStorager
{
}

public class UgsStorager : IStorager
{
}