using System.Collections.Generic;
using UnityEngine;

public class PoolManager : SharpSingleton<PoolManager>
{
    private Dictionary<PoolToken, PoolContent> sharpItem;
    private Dictionary<PoolToken, PoolContent> monoItem;
    protected override void Initialize()
    {
        
    }

    public void Initialize4Sharp<T>(int capacity) where T : IRecyclable, new()
    {
        
    }

    public void Initialize4Mono<T>(int capacity, int rootName) where T : MonoBehaviour, IRecyclable
    {
        
    }

    public T Take<T>() where T : IRecyclable
    {
        return default;
    }

    public void Back<T>(T obj) where T : IRecyclable
    {
        obj.Recycle();
        if (typeof(T) == typeof(GameObject))
        {
            GameObject o = obj as GameObject;
            o.SetActive(false);
        }
    }
}

public sealed class PoolToken
{
    private uint id;
}

public class PoolContent
{
    private int capacity;
    private List<IRecyclable> items;
}

public interface IRecyclable
{
    public void Recycle();
}