using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[DisallowMultipleComponent]
public class BasePanel : MonoBehaviour
{
    public Transform Root { get; private set; }
    public virtual void OnCreate()
    {
        Root = this.transform.Find(nameof(Root));
    }

    public virtual void OnShow()
    {
    }

    public virtual void OnUpdate()
    {
    }

    public virtual void OnHide()
    {
    }

    public virtual void OnDispose()
    {
    }
    
#if UNITY_EDITOR
    private void OnValidate()
    {
        Root = this.transform.Find(nameof(Root));
    }
#endif
}

