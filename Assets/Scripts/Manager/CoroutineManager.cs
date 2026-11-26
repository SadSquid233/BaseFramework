using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineManager : MonoSingleton<CoroutineManager>
{
    public void StopStartIt(ref Coroutine coroutine, IEnumerator iEnumerator)
    {
        if (coroutine != null) StopCoroutine(coroutine);
        coroutine = StartCoroutine(iEnumerator);
    }

    public void DisposeStopIt(ref Coroutine coroutine)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }
    }

    public void StartIt(ref Coroutine coroutine,IEnumerator iEnumerator)
    {
        coroutine = StartCoroutine(iEnumerator);
    }

    public void StopIt(Coroutine coroutine)
    {
        if (coroutine != null) StopCoroutine(coroutine);
    }
}