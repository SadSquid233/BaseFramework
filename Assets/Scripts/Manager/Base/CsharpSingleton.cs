using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CsharpSingleton<T> where T : CsharpSingleton<T>
{
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                var constructorInfo = typeof(T).GetConstructor(
                    BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    Type.EmptyTypes,
                    null
                );
                if (constructorInfo != null)
                {
                    instance = (T)constructorInfo.Invoke(null);
                    GlobalHandler.AddInitializer<T>(instance.Initialize());
                }
                else
                {
                    throw new MissingMethodException($"类型:[{typeof(T).Name}]没有实现创建单例所需的私有无参构造函数");
                }
            }

            return instance;
        }
    }

    private static T instance;

    protected virtual UniTask Initialize() => UniTask.CompletedTask;
}