using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToolButton : MonoBehaviour
{
    [SerializeField] ToolModeController controller;
    [SerializeField] Image selectedVisual;
    [SerializeField] ETool toolToSelect;

    private void OnEnable()
    {
        controller.OnToolChanged += OnToolChangedCallback;
    }

    private void OnDisable()
    {
        controller.OnToolChanged -= OnToolChangedCallback;
    }

    public void ButtonPressed()
    {
        controller.ChangeTool(toolToSelect);
    }

    private void OnToolChangedCallback(ETool mode)
    {
        if (mode == toolToSelect)
        {
            selectedVisual.gameObject.SetActive(true);
        }
        else
        {
            selectedVisual.gameObject.SetActive(false);
        }
    }
}
