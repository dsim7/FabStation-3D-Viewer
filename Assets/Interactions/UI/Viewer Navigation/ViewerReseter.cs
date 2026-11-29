using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewerReseter : MonoBehaviour
{
    [SerializeField] private Transform modelPivot;
    [SerializeField] private Camera viewerCamera;
    [SerializeField] private MeasureController measureController;

    private Vector3 initialPivotPosition;
    private Quaternion initialPivotRotation;
    private Vector3 initialModelPosition;
    private Quaternion initialModelRotation;
    private Vector3 initialCameraPosition;
    private Quaternion initialCameraRotation;

    private void Awake()
    {
        initialPivotPosition = modelPivot.position;
        initialPivotRotation = modelPivot.rotation;

        initialModelPosition = modelPivot.GetChild(0).localPosition;
        initialModelRotation = modelPivot.GetChild(0).localRotation;

        initialCameraPosition = viewerCamera.transform.position;
        initialCameraRotation = viewerCamera.transform.rotation;
    }

    public void ResetView()
    {
        measureController.ClearMeasurements();

        modelPivot.position = initialPivotPosition;
        modelPivot.rotation = initialPivotRotation;

        Transform model = modelPivot.GetChild(0);
        model.localPosition = initialModelPosition;
        model.localRotation = initialModelRotation;

        viewerCamera.transform.position = initialCameraPosition;
        viewerCamera.transform.rotation = initialCameraRotation;
    }
}
