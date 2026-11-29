
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Processes the Mesh and extracts the Sharp/Feature Edges and Corner Vertices
/// </summary>
public class MeshFeatureExtractor : MonoBehaviour
{
    [SerializeField] private float sharpEdgeAngle = 30f;

    public class MeshEdgeData
    {
        public Transform meshTransform;
        public Vector3[] vertices;
        public List<EdgeData> sharpEdges;
        public List<int> cornerVertices;
    }

    public class EdgeData
    {
        public int vertexA;
        public int vertexB;
    }

    private struct Edge
    {
        public int vertexA;
        public int vertexB;

        public Edge(int a, int b)
        {
            vertexA = Mathf.Min(a, b);
            vertexB = Mathf.Max(a, b);
        }

        public override bool Equals(object obj)
        {
            if (obj is not Edge other)
                return false;

            return vertexA == other.vertexA &&
                   vertexB == other.vertexB;
        }

        public override int GetHashCode()
        {
            return System.HashCode.Combine(vertexA, vertexB);
        }
    }

    private class EdgeAnalysis
    {
        public List<Vector3> adjacentNormals = new();
    }

    private readonly List<MeshEdgeData> meshResults = new();

    public IReadOnlyList<MeshEdgeData> MeshResults => meshResults;

    private void Start()
    {
        ExtractAllMeshes();
    }

    public void ExtractAllMeshes()
    {
        meshResults.Clear();

        MeshFilter[] meshFilters =
            GetComponentsInChildren<MeshFilter>();

        foreach (MeshFilter meshFilter in meshFilters)
        {
            MeshEdgeData result = ExtractMesh(meshFilter);

            meshResults.Add(result);

            Debug.Log(
                $"{meshFilter.name}: {result.sharpEdges.Count} sharp edges"
            );
        }
    }

    private MeshEdgeData ExtractMesh(MeshFilter meshFilter)
    {
        Mesh mesh = meshFilter.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        Dictionary<Edge, EdgeAnalysis> edges = new();

        for (int i = 0; i < triangles.Length; i += 3)
        {
            // Calculate the normal for the triangle and add it as an adjacent normal for each edge of the triangle
            int a = triangles[i];
            int b = triangles[i + 1];
            int c = triangles[i + 2];

            Vector3 normal = Vector3.Cross(
                vertices[b] - vertices[a],
                vertices[c] - vertices[a]
            ).normalized;

            AddEdgeAndAdjacentNormal(edges, a, b, normal);
            AddEdgeAndAdjacentNormal(edges, b, c, normal);
            AddEdgeAndAdjacentNormal(edges, c, a, normal);
        }

        List<EdgeData> sharpEdges = FindSharpEdges(edges);

        List<int> cornerVertices = FindCornerVertices(sharpEdges);

        return new MeshEdgeData
        {
            meshTransform = meshFilter.transform,
            vertices = vertices,
            sharpEdges = sharpEdges,
            cornerVertices = cornerVertices
        };
    }

    private void AddEdgeAndAdjacentNormal(
        Dictionary<Edge, EdgeAnalysis> edges,
        int a,
        int b,
        Vector3 normal)
    {
        Edge edge = new Edge(a, b);

        if (!edges.TryGetValue(edge, out EdgeAnalysis analysis))
        {
            analysis = new EdgeAnalysis();
            edges.Add(edge, analysis);
        }

        analysis.adjacentNormals.Add(normal);
    }

    private List<EdgeData> FindSharpEdges(Dictionary<Edge, EdgeAnalysis> edges)
    {
        List<EdgeData> sharpEdges = new();

        foreach (var pair in edges)
        {
            Edge edge = pair.Key;
            List<Vector3> normals = pair.Value.adjacentNormals;

            bool isSharp = normals.Count == 1;

            // Check the normals of the adjacent faces of the edge. If it is greater than our
            // threshold, it is a sharp/feature edge
            for (int i = 0; !isSharp && i < normals.Count; i++)
            {
                for (int j = i + 1; j < normals.Count; j++)
                {
                    float angle = Vector3.Angle(
                        normals[i],
                        normals[j]
                    );

                    if (angle > sharpEdgeAngle)
                    {
                        isSharp = true;
                        break;
                    }
                }
            }

            if (isSharp)
            {
                sharpEdges.Add(new EdgeData
                {
                    vertexA = edge.vertexA,
                    vertexB = edge.vertexB
                });
            }
        }

        return sharpEdges;
    }

    private List<int> FindCornerVertices(List<EdgeData> sharpEdges)
    {
        Dictionary<int, int> vertexDegrees = new();

        foreach (var edge in sharpEdges)
        {
            IncrementDegree(vertexDegrees, edge.vertexA);
            IncrementDegree(vertexDegrees, edge.vertexB);
        }

        List<int> corners = new();

        foreach (var vertex in vertexDegrees)
        {
            if (vertex.Value >= 2)
                corners.Add(vertex.Key);
        }

        return corners;
    }

    private void IncrementDegree(
        Dictionary<int, int> degrees,
        int vertex)
    {
        if (degrees.ContainsKey(vertex))
            degrees[vertex]++;
        else
            degrees.Add(vertex, 1);
    }
}
