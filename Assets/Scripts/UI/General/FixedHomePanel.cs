using System;

public partial class HomePanel
{
    private void Awake()
    {
        _ = this.GetComponent<HomePanel>() ?? this.gameObject.AddComponent<HomePanel>();
        _AutoBindComponents();
        NewAwake();
    }

    private void _AutoBindComponents()
    {
        
    }
}