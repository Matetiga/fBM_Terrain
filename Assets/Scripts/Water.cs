using UnityEngine;

public class Water : MonoBehaviour
{

    public void GenerateWater(int width, int depth, float waterHeight, float waveSpeed, float waveAmplitude){

        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        if (meshFilter == null) meshFilter = gameObject.AddComponent<MeshFilter>();
        
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();


        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[width * depth];
        int[] triangles = new int[(width - 1) * (depth - 1) *6];
        Vector2[] uvs = new Vector2[width * depth];

        int triIndex = 0;
        int vertIndex = 0;
        
        // Use same loop order as terrain (z outer, x inner) to match triangle indexing
        for(int z = 0; z < depth; z++)
        {
            for(int x = 0; x < width; x++){

                vertices[vertIndex] = new Vector3(x, waterHeight, z);
                uvs[vertIndex] = new Vector2((float)x / (width-1) , (float)z / (depth-1) );

                if ( x < width - 1 && z < depth -1)
                {
                    // Anti ClockWise Orientation
                    triangles[triIndex + 0] = vertIndex ; // bottom left 
                    triangles[triIndex + 1] = vertIndex + width ; // top left 
                    triangles[triIndex + 2] = vertIndex + 1; // bottom right 

                    triangles[triIndex + 3] = vertIndex + 1; // bottom right
                    triangles[triIndex + 4] = vertIndex + width; // top left 
                    triangles[triIndex + 5] = vertIndex + width + 1; // top right  
                    triIndex += 6;
                }
                vertIndex++;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        meshFilter.mesh = mesh;
        mesh.RecalculateNormals(); // to ensure lightning works properly 

        meshRenderer.sharedMaterial.SetFloat("_WaterLevel", waterHeight);
        meshRenderer.sharedMaterial.SetFloat("_WaveSpeed", waveSpeed);
        meshRenderer.sharedMaterial.SetFloat("_WaveAmplitude", waveAmplitude);

    }
}
