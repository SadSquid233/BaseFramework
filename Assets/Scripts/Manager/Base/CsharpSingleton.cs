using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class CsharpSingleton<T> where T : CsharpSingleton<T>
{
    public static T Instance
    {
        get
        {
            if (initializeStatus != InitializeStatus.None && initializeStatus != InitializeStatus.Initialized)
            {
                throw new InvalidOperationException("单例未创建成功");
            }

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
                    initializeStatus = InitializeStatus.Loading;
                    GlobalHandler.AddInitializer<T>(instance.Initialize);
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
    private static InitializeStatus initializeStatus;

    protected virtual UniTask Initialize()
    {
        initializeStatus = InitializeStatus.Initialized;
        return UniTask.CompletedTask;
    }
}