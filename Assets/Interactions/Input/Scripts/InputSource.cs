using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InputSource : MonoBehaviour
{
    public event Action<Vector2> DragStarted;
    public event Action<Vector2, Vector2> Dragged;
    public event Action DragEnded;

    public event Action<float> ZoomInput;

    protected void RaiseDragStarted(Vector2 position)
        => DragStarted?.Invoke(position);

    protected void RaiseDragged(Vector2 screenPosition, Vector2 delta)
        => Dragged?.Invoke(screenPosition, delta);

    protected void RaiseDragEnded()
        => DragEnded?.Invoke();

    protected void RaiseZoomInput(float delta)
        => ZoomInput?.Invoke(delta);
}
