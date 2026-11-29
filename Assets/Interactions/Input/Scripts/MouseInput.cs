using System;
using UnityEngine;
using UnityEngine.UIElements;

public class MouseInput : InputSource
{
    private Vector2 previousPosition;
    private bool isDragging;

    private void Update()
    {
        ProcessDragInput();
        ProcessZoomInput();
    }

    private void ProcessDragInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            previousPosition = Input.mousePosition;

            RaiseDragStarted(previousPosition);
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            Vector2 currentPosition = Input.mousePosition;
            Vector2 delta = currentPosition - previousPosition;

            if (delta.sqrMagnitude > 0f)
                RaiseDragged(Input.mousePosition, delta);

            previousPosition = currentPosition;
        }

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            RaiseDragEnded();
        }
    }

    private void ProcessZoomInput()
    {
        float scrollDelta = Input.mouseScrollDelta.y;

        if (scrollDelta != 0f)
            RaiseZoomInput(scrollDelta);
    }

    private void OnDisable()
    {
        if (isDragging)
            RaiseDragEnded();

        isDragging = false;
    }
}