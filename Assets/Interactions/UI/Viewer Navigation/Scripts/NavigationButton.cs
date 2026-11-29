
using UnityEngine;
using UnityEngine.UI;

public class NavigationButton : MonoBehaviour
{
    [SerializeField] NavigationModeController _controller;
    [SerializeField] Button _button;
    [SerializeField] ENavMode _navMode;

    private void OnEnable()
    {
        _button = GetComponent<Button>();
        _controller.OnNavigationModeChanged += OnModeChangedCallback;

        if (_navMode == ENavMode.Rotate)
            ButtonPressed();
    }

    private void OnDisable()
    {
        _controller.OnNavigationModeChanged -= OnModeChangedCallback;
    }

    public void ButtonPressed()
    {
        _controller.ChangeNavMode(_navMode);
    }

    private void OnModeChangedCallback(ENavMode mode)
    {
        if (mode == _navMode)
        {
            _button.interactable = false;
        }
        else
        {
            _button.interactable = true;
        }
    }
}
