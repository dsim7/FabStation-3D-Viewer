
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Uses the Mesh's extracted sharp edges and corner vertices to resolve snapping of the
/// the cursor to the closest feature.
/// </summary>
public class SnapResolver : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MeshFeatureExtractor featureExtractor;
    [SerializeField] private Camera viewerCamera;

    [Header("Settings")]
    [SerializeField] private float snapDistance = 12f;
    [SerializeField] private LayerMask modelLayerMask;

    public SnapResult Resolve(
        Vector2 screenPosition,
        RaycastHit surfaceHit)
    {
        // Try corners first.
        if (TryFindCorner(screenPosition, out Vector3 corner))
            return new SnapResult(corner, SnapType.Corner);

        // Then try feature edges.
        if (TryFindEdge(screenPosition, out Vector3 edgePoint))
            return new SnapResult(edgePoint, SnapType.Edge);

        // Otherwise use the original surface hit.
        return new SnapResult(surfaceHit.point, SnapType.Surface);
    }

    private bool TryFindCorner(
        Vector2 screenPosition,
        out Vector3 result)
    {
        result = Vector3.zero;
        float closestDistance = snapDistance;
        bool found = false;

        foreach (var meshData in featureExtractor.MeshResults)
        {
            foreach (int vertexIndex in meshData.cornerVertices)
            {
                // Convert candidate corner to world space
                Vector3 worldPosition =
                    meshData.meshTransform.TransformPoint(
                        meshData.vertices[vertexIndex]
                    );

                // Convert to screen space
                Vector3 screenPoint =
                    viewerCamera.WorldToScreenPoint(worldPosition);

                // Ignore corners behind the camera
                if (screenPoint.z <= 0f)
                    continue;

                // Calculate distance of corner from the cursor in screen space
                float distance = Vector2.Distance(
                    screenPosition,
                    new Vector2(screenPoint.x, screenPoint.y)
                );

                if (distance < closestDistance && IsVisible(worldPosition))
                {
                    closestDistance = distance;
                    result = worldPosition;
                    found = true;
                }
            }
        }

        return found;
    }

    // Edge case non-geometric corners: when the mesh has 2 or more sharp edges along a non-geometric corner,
    // these are identified as corners

    private bool TryFindEdge(
        Vector2 screenPosition,
        out Vector3 result)
    {
        result = Vector3.zero;
        float closestDistance = snapDistance;
        bool found = false;

        foreach (var meshData in featureExtractor.MeshResults)
        {
            foreach (var edge in meshData.sharpEdges)
            {
                // Convert edge points to world space from local
                Vector3 worldA = meshData.meshTransform.TransformPoint(
                    meshData.vertices[edge.vertexA]
                );

                Vector3 worldB = meshData.meshTransform.TransformPoint(
                    meshData.vertices[edge.vertexB]
                );

                // Clip edge to camera near plane.
                if (!TryClipEdgeToNearPlane(ref worldA, ref worldB))
                    continue;

                // Convert clipped edge points to screen space.
                Vector3 screenA =
                    viewerCamera.WorldToScreenPoint(worldA);

                Vector3 screenB =
                    viewerCamera.WorldToScreenPoint(worldB);

                Vector2 a = new(screenA.x, screenA.y);
                Vector2 b = new(screenB.x, screenB.y);

                // Find the closest point between the points (ratio between points a and b)
                float t = ClosestPointOnSegment(
                    screenPosition,
                    a,
                    b
                );

                // Lerp to find the coordinates of the point
                Vector2 closestScreenPoint = Vector2.Lerp(a, b, t);

                // Get cursor distance to that position
                float distance = Vector2.Distance(
                    screenPosition,
                    closestScreenPoint
                );

                if (distance < closestDistance)
                {
                    // Account for perspective projection: a point at the midpoint of a screen isn't necessarily
                    // the midpoint in 3D space. Use the camera depths (z) to get the actual world ratio (t) between points A and B
                    // Lerp with that ratio and get the true closest world position
                    float worldT = t * screenA.z / (screenB.z * (1f - t) + screenA.z * t);

                    Vector3 candidatePosition = Vector3.Lerp(worldA, worldB, worldT);

                    if (!IsVisible(candidatePosition))
                        continue;

                    closestDistance = distance;
                    result = candidatePosition;
                    found = true;
                }
            }
        }

        return found;
    }

    // Hidden edges: we don't check if the edge is occluded. We might snap to an edge behind the model
    // Performance: we check every edge every time. Large meshes could become a problem.

    private float ClosestPointOnSegment(
        Vector2 point,
        Vector2 a,
        Vector2 b)
    {
        Vector2 segment = b - a;

        float lengthSquared = segment.sqrMagnitude;

        if (lengthSquared == 0f)
            return 0f;

        // Vector projection, clamped to 0 and 1 (0.5 represents the halfway point)
        return Mathf.Clamp01(
            Vector2.Dot(point - a, segment) / lengthSquared
        );
    }

    // Edge case: if one vertex of an edge is behind the camera, we clip the vertex at the camera's near plane
    private bool TryClipEdgeToNearPlane(
        ref Vector3 worldA,
        ref Vector3 worldB)
    {
        Transform cameraTransform = viewerCamera.transform;

        Vector3 cameraA = cameraTransform.InverseTransformPoint(worldA);
        Vector3 cameraB = cameraTransform.InverseTransformPoint(worldB);

        float near = viewerCamera.nearClipPlane;

        // Both endpoints are behind the near plane.
        if (cameraA.z < near && cameraB.z < near)
            return false;

        // Both endpoints are in front of the near plane.
        if (cameraA.z >= near && cameraB.z >= near)
            return true;

        // One endpoint is behind. Find the intersection.
        float t = (near - cameraA.z) / (cameraB.z - cameraA.z);

        Vector3 intersection = Vector3.Lerp(cameraA, cameraB, t);

        if (cameraA.z < near)
            cameraA = intersection;
        else
            cameraB = intersection;

        worldA = cameraTransform.TransformPoint(cameraA);
        worldB = cameraTransform.TransformPoint(cameraB);

        return true;
    }

    private bool IsVisible(Vector3 candidatePosition)
    {
        Vector3 direction = candidatePosition - viewerCamera.transform.position;
        float distance = direction.magnitude;

        return !Physics.Raycast(
            viewerCamera.transform.position,
            direction.normalized,
            distance - 0.01f,
            modelLayerMask
        );
    }
}
