using UnityEngine;

public class ModelRotator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform modelPivot;
    [SerializeField] private Camera viewerCamera;
    [SerializeField] private GameObject pivotVisual;
    [SerializeField] private NavigationModeController navController;
    [SerializeField] private MeasureController measureController;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 0.3f;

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

        inputSource.DragStarted += HandleDragStarted;
        inputSource.Dragged += HandleDrag;
        inputSource.DragEnded += HandleDragEnded;
    }

    private void OnDisable()
    {
        if (inputSource == null)
            return;

        inputSource.DragStarted -= HandleDragStarted;
        inputSource.Dragged -= HandleDrag;
        inputSource.DragEnded -= HandleDragEnded;
    }

    private void HandleDragStarted(Vector2 position)
    {
        if (measureController.IsCapturingDrag)
            return;

        if (navController.CurrentNavigationMode == ENavMode.Rotate)
            pivotVisual.SetActive(true);
    }

    private void HandleDragEnded()
    {
        pivotVisual.SetActive(false);
    }

    private void HandleDrag(Vector2 screenPosition, Vector2 delta)
    {
        if (measureController.IsCapturingDrag ||
            navController.CurrentNavigationMode != ENavMode.Rotate)
            return;

        float horizontalRotation = -delta.x * rotationSpeed;
        float verticalRotation = delta.y * rotationSpeed;

        modelPivot.Rotate(
            viewerCamera.transform.up,
            horizontalRotation,
            Space.World
        );

        modelPivot.Rotate(
            viewerCamera.transform.right,
            verticalRotation,
            Space.World
        );
    }
}