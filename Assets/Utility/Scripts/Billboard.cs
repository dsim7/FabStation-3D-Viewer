using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private Camera viewerCamera;

    private void LateUpdate()
    {
        if (viewerCamera == null)
        {
            viewerCamera = Camera.main;
        }

        transform.rotation = viewerCamera.transform.rotation;
    }
}