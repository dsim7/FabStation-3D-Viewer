using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavigationModeController : MonoBehaviour
{
    public ENavMode CurrentNavigationMode { get; private set; }

    public event Action<ENavMode> OnNavigationModeChanged = delegate { };

    public void ChangeNavMode(ENavMode state)
    {
        if (CurrentNavigationMode == state)
            CurrentNavigationMode = ENavMode.Rotate;
        else
            CurrentNavigationMode = state;
        OnNavigationModeChanged(state);
        Debug.Log($"State changed: {CurrentNavigationMode}");
    }
}
