using UnityEngine;

public class ViewerPanner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform modelPivot;
    [SerializeField] private Transform model;
    [SerializeField] private Camera viewerCamera;
    [SerializeField] private NavigationModeController navController;
    [SerializeField] private MeasureController measureController;

    [Header("Pan")]
    [SerializeField] private float panSpeed = 0.002f;

    private InputSource inputSource;

    private void OnEnable()
    {
        inputSource = GetComponent<InputSource>();

        inputSource.Dragged += HandleDrag;
    }

    private void OnDisable()
    {
        inputSource.Dragged -= HandleDrag;
    }

    private void HandleDrag(Vector2 screenPosition, Vector2 delta)
    {
        if (measureController.IsCapturingDrag ||
            navController.CurrentNavigationMode != ENavMode.Move)
            return;

        PanCamera(delta);
    }

    private void PanCamera(Vector2 delta)
    {
        float distance = Vector3.Distance(
            viewerCamera.transform.position,
            modelPivot.position
        );

        float worldUnitsPerPixel =
            2f * distance *
            Mathf.Tan(viewerCamera.fieldOfView * 0.5f * Mathf.Deg2Rad)
            / viewerCamera.pixelHeight;

        Vector3 movement =
        viewerCamera.transform.right * -delta.x +
        viewerCamera.transform.up * -delta.y;

        movement *= worldUnitsPerPixel;

        // Move the pivot.
        modelPivot.position += movement;

        // Compensate for the parent's movement.
        model.localPosition -= modelPivot.InverseTransformVector(movement);

        // Move the camera.
        viewerCamera.transform.position += movement;
    }
}
