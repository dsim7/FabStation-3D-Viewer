using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class MeasureController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ToolModeController toolModeController;
    [SerializeField] private Camera viewerCamera;
    [SerializeField] private Transform modelRoot;
    [SerializeField] private LayerMask modelLayerMask;
    [SerializeField] private LineRenderer measurementLinePrefab; 
    [SerializeField] private TextMeshPro distanceLabelPrefab; 
    [SerializeField] private SnapResolver snapResolver;

    [SerializeField] private GameObject snapDebugMarker;

    private readonly List<GameObject> measurements = new();

    private SnapType currentSnapType;

    public bool IsCapturingDrag { get; private set; }

    private Vector3? firstPoint;

    private Vector3 currentPointLocal;
    private bool hasValidCurrentPoint;
    private InputSource inputSource;

    private void Awake()
    {
        inputSource = GetComponent<InputSource>();

        snapDebugMarker.SetActive(false);
    }

    private void OnEnable()
    {
        inputSource.DragStarted += HandleDragStarted;
        inputSource.Dragged += HandleDragged;
        inputSource.DragEnded += HandleDragEnded;

        toolModeController.OnToolChanged += HandleToolChanged;
    }

    private void OnDisable()
    {
        inputSource.DragStarted -= HandleDragStarted;
        inputSource.Dragged -= HandleDragged;
        inputSource.DragEnded -= HandleDragEnded;

        toolModeController.OnToolChanged -= HandleToolChanged;
    }
    public void ClearMeasurements()
    {
        foreach (GameObject measurement in measurements)
        {
            Destroy(measurement);
        }

        measurements.Clear();
        CancelUnfinishedMeasurement();
    }

    private void HandleDragStarted(Vector2 screenPosition)
    {
        if (toolModeController.CurrentTool != ETool.Measure)
            return;

        if (!TryGetSnappedPoint(screenPosition, out currentPointLocal))
            return;

        IsCapturingDrag = true;
        hasValidCurrentPoint = true;
    }

    private void HandleDragged(Vector2 screenPosition, Vector2 delta)
    {
        if (!IsCapturingDrag)
            return;

        hasValidCurrentPoint = TryGetSnappedPoint(
            screenPosition,
            out currentPointLocal
        );

        if (hasValidCurrentPoint)
        {
            snapDebugMarker.SetActive(true);

            snapDebugMarker.transform.position =
                modelRoot.TransformPoint(currentPointLocal);

            Debug.Log($"Snap: {currentSnapType}");
        }
        else
        {
            snapDebugMarker.SetActive(false);
        }
    }

    private void HandleDragEnded()
    {
        if (!IsCapturingDrag)
            return;

        IsCapturingDrag = false;
        snapDebugMarker.SetActive(false);

        if (hasValidCurrentPoint)
            PlacePoint(currentPointLocal);

        hasValidCurrentPoint = false;
    }

    private void PlacePoint(Vector3 localPosition)
    {
        if (firstPoint == null)
        {
            firstPoint = localPosition;
            Debug.Log("First measurement point placed.");
            return;
        }

        Vector3 secondPoint = localPosition;

        // Create the measurement line.
        LineRenderer line = Instantiate(
            measurementLinePrefab,
            modelRoot
        );

        line.useWorldSpace = false;
        line.SetPosition(0, firstPoint.Value);
        line.SetPosition(1, secondPoint);

        // Calculate distance in world space.
        Vector3 worldStart = modelRoot.TransformPoint(firstPoint.Value);
        Vector3 worldEnd = modelRoot.TransformPoint(secondPoint);

        float distance = Vector3.Distance(worldStart, worldEnd) * 1000f;

        // Create the distance label at the midpoint.
        TextMeshPro label = Instantiate(
            distanceLabelPrefab,
            modelRoot
        );

        Vector3 midpoint = (firstPoint.Value + secondPoint) / 2f;

        label.transform.localPosition = midpoint + Vector3.up * 0.1f;
        label.text = $"{distance:F2} mm";

        firstPoint = null;
        
        measurements.Add(line.gameObject);
        measurements.Add(label.gameObject);

        Debug.Log($"Measurement completed: {distance:F2} mm");
    }

    private void HandleToolChanged(ETool activeTool)
    {
        if (activeTool != ETool.Measure)
            CancelUnfinishedMeasurement();
    }

    private void CancelUnfinishedMeasurement()
    {
        IsCapturingDrag = false;
        hasValidCurrentPoint = false;
        firstPoint = null;
    }

    private bool TryGetSnappedPoint(
        Vector2 screenPosition,
        out Vector3 localPosition)
    {
        localPosition = Vector3.zero;

        Ray ray = viewerCamera.ScreenPointToRay(screenPosition);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Infinity,
            modelLayerMask))
        {
            return false;
        }

        SnapResult snap = snapResolver.Resolve(screenPosition, hit);

        currentSnapType = snap.Type;
        localPosition = modelRoot.InverseTransformPoint(snap.Position);

        return true;
    }
}
