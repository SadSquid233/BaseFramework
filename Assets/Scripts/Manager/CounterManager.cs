using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CounterManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

public class Counter
{
    private int nowCount;
    private int totalCount;
    private CountType countType;
    public bool IsReached => nowCount >= totalCount;

    public Counter(int nowCount, int totalCount, CountType countType)
    {
        this.nowCount = nowCount;
        this.totalCount = totalCount;
        this.countType = countType;
    }

    public bool Add(int step)
    {
        nowCount += step;
        if (countType is CountType.Cycle)
        {
            nowCount = 0;
        }
        return IsReached;
    }
}

public enum CountType
{
    None,
    Once,
    Cycle,
}
