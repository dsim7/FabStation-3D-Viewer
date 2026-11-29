using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolModeController : MonoBehaviour
{
    public ETool CurrentTool { get; private set; }

    public event Action<ETool> OnToolChanged = delegate { };

    public void ChangeTool(ETool tool)
    {
        if (CurrentTool == tool)
        {
            CurrentTool = ETool.None;
            OnToolChanged(ETool.None);
        }
        else
        {
            CurrentTool = tool;
            OnToolChanged(tool);
        }

        Debug.Log($"State changed: {CurrentTool}");
    }
}
