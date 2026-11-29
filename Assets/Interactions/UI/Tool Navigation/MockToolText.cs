using TMPro;
using UnityEngine;

public class MockToolPanel : MonoBehaviour
{
    [SerializeField] private ToolModeController toolModeController;
    [SerializeField] private TextMeshProUGUI messageText;

    private void OnEnable()
    {
        toolModeController.OnToolChanged += HandleToolChanged;

        UpdateMessage(toolModeController.CurrentTool);
    }

    private void OnDisable()
    {
        toolModeController.OnToolChanged -= HandleToolChanged;
    }

    private void HandleToolChanged(ETool tool)
    {
        UpdateMessage(tool);
    }

    private void UpdateMessage(ETool tool)
    {
        switch (tool)
        {
            case ETool.Visuals:
                messageText.text = "Visual tool is not yet implemented.";
                break;

            case ETool.Capture:
                messageText.text = "Capture tool is not yet implemented.";
                break;

            case ETool.Camber:
                messageText.text = "Camber tool is not yet implemented.";
                break;

            default:
                messageText.text = "";
                break;
        }
    }
}