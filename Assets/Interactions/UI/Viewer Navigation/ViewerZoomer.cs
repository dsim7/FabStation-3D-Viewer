using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewerZoomer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform modelPivot;
    [SerializeField] private Camera viewerCamera;
    [SerializeField] private NavigationModeController navController;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 1f;
    [SerializeField] private float minZoomDistance = 1f;
    [SerializeField] private float maxZoomDistance = 30f;

    private InputSource inputSource;

    private void Awake()
    {
        inputSource = GetComponent<InputSource>();

        if (inputSource == null)
        {
            Debug.LogError(
                "Drag input behaviour must implement IDragInputSource.",
                this
            );
        }
    }

    private void OnEnable()
    {
        if (inputSource == null)
            return;

        inputSource.ZoomInput += HandleZoom;
    }

    private void OnDisable()
    {
        if (inputSource == null)
            return;

        inputSource.ZoomInput -= HandleZoom;
    }

    private void HandleZoom(float delta)
    {
        Vector3 directionToPivot =
            modelPivot.position - viewerCamera.transform.position;

        float currentDistance = directionToPivot.magnitude;

        float newDistance = Mathf.Clamp(
            currentDistance - delta * zoomSpeed,
            minZoomDistance,
            maxZoomDistance
        );

        viewerCamera.transform.position =
            modelPivot.position -
            directionToPivot.normalized * newDistance;
    }
}
