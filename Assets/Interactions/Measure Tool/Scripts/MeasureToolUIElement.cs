using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeasureToolUIElement : MonoBehaviour
{
    [SerializeField] private ToolModeController toolController;

    private void Awake()
    {
        gameObject.SetActive(false);
        toolController.OnToolChanged += OnToolChanged;
    }

    private void OnToolChanged(ETool tool)
    {
        gameObject.SetActive(tool == ETool.Measure);
    }
}
