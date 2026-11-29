
using UnityEngine;

/// <summary>
/// Draw the feature edges of the Mesh
/// </summary>
public class MeshFeatureDebugDrawer : MonoBehaviour
{
    [SerializeField] private MeshFeatureExtractor extractor;
    [SerializeField] private Color edgeColor = Color.yellow;

    private void OnDrawGizmos()
    {
        if (extractor == null || extractor.MeshResults == null)
            return;

        Gizmos.color = edgeColor;

        foreach (var meshData in extractor.MeshResults)
        {
            foreach (var edge in meshData.sharpEdges)
            {
                Vector3 a = meshData.meshTransform.TransformPoint(
                    meshData.vertices[edge.vertexA]
                );

                Vector3 b = meshData.meshTransform.TransformPoint(
                    meshData.vertices[edge.vertexB]
                );

                Gizmos.DrawLine(a, b);
            }
        }
    }
}
