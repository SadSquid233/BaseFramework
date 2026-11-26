using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : MonoBehaviour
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

public class Timer
{
    private float nowTime;
    private float totalTime;
    private TimeType timeType;

    public Timer(float nowTime, float totalTime, TimeType timeType)
    {
        this.nowTime = nowTime;
        this.totalTime = totalTime;
        this.timeType = timeType;
    }
}

public enum TimeType
{
    Scaled,
    Unscaled,
    RealTime,
    FixedTime,
}