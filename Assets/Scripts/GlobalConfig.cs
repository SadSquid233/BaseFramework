using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public readonly struct LevelConfig
{
    
}

public class GlobalConfig
{
    public IReadOnlyCollection<LevelConfig> Configs;
    public GlobalConfig()
    {
        foreach (var config in Configs)
        {
            
        }
    }
}
