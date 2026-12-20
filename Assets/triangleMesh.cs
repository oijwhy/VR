using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class triangleMesh : MonoBehaviour
{
    public bool pointLeft = true;
    public float width = 0.04f;
    public float height = 0.05f;
    public bool doubleSided = true;

    private void Awake()
    {
        BuildTriangleMesh();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
            BuildTriangleMesh();
    }

    public void BuildTriangleMesh()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null) return;

        float halfW = width * 0.5f;
        float halfH = height * 0.5f;

        float sign = pointLeft ? 1f : -1f;

        Vector3 tip = new Vector3(-halfW * sign, 0f, 0f);
        Vector3 topCorner = new Vector3(halfW * sign, halfH, 0f);
        Vector3 bottomCorner = new Vector3(halfW * sign, -halfH, 0f);

        Mesh mesh = new Mesh();
        mesh.name = pointLeft ? "LeftChevronTriangle" : "RightChevronTriangle";

        if (doubleSided)
        {
            mesh.vertices = new Vector3[]
            {
                tip, topCorner, bottomCorner,
                tip, bottomCorner, topCorner
            };
            mesh.triangles = new int[]
            {
                0, 1, 2,
                3, 4, 5
            };
        }
        else
        {
            mesh.vertices = new Vector3[] { tip, topCorner, bottomCorner };
            mesh.triangles = new int[] { 0, 1, 2 };
        }

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mf.sharedMesh = mesh;
    }
}
