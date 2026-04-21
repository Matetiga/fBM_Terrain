using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TerrainGenerator : MonoBehaviour
{

    [Header("Terrain Generation")]
    [Range(10, 256)]
    public int width = 128;
    [Range(10, 256)]
    public int depth = 128;
    [Range(0,50)]
    public float heightMultiplier = 20f;
[Header("Noise Settings")]
    [Range(0,40)]
    public float noiseScale = 20f;
    // An octave: we add multiple layers of noise on top of each other
    // each layer has different frequency and amplitude, which makes the end result more noisy 
    public int octave = 4;
    [Range(0, 1)]
    public float persistance = 0.5f;
    [Range(0,5)]
    public float lacunarity = 2f;

    // to generate a pseudo random number
    public int seed;
    // this offset allows us to view a specific position in the Perlin Noise Map
    // This Map is a "pre-existing" map, therefore the offset shows a position on it
    public Vector2 offset;

    [Header("Live Preview")]
    public bool autoUpdate = true;

    [Header("Material Settings")]
    public Gradient colorGradient;


    [Header("Water")]
    [Tooltip("Y position of the water plane in local space")]
    [Range(0, 30)]
    public float waterHeight = 14f;
    [Tooltip("Optional material to apply to the water mesh")]
    public Material waterMaterial;
    [Tooltip("Reference to the Water GameObject with Water script attached")]
    public Water waterComponent;

    [Range(0, 1)]
    public float waveSpeed = 0.2f;

    [Range(0, 2)]
    public float waveAmplitude = 1.0f;

    void Start(){
        // create terrain then water at start
        GenerateTerrain();
        GenerateWater();
    }
    
    void GenerateWater()
    {
        if (waterComponent != null)
        {
            waterComponent.GenerateWater(width, depth, waterHeight, waveSpeed, waveAmplitude);
            
            // Apply water material if provided
            if (waterMaterial != null)
            {
                MeshRenderer waterRenderer = waterComponent.GetComponent<MeshRenderer>();
                if (waterRenderer != null)
                {
                    waterRenderer.sharedMaterial = waterMaterial;
                }
            }
        }
    }

    void OnValidate()
    {
        if(autoUpdate)
        {
            GenerateTerrain();
            GenerateWater();
        }

    }

    void GenerateTerrain()
    {
        float[,] perlinNoiseMap = Noise.GeneratePerlinNoise(width, depth, seed, noiseScale, octave, persistance, lacunarity, offset);

        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        if (meshFilter == null) meshFilter = gameObject.AddComponent<MeshFilter>();

        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[width * depth];
        // the total number of Indices 
        int[] triangles = new int[(width - 1) * (depth - 1) *6];
        Vector2[] uvs = new Vector2[width * depth];


        int vertIndex = 0;
        int triIndex = 0;
        for (int y = 0; y < depth; y++)
        {   
            for (int x = 0; x < width; x++)
            {
                float height = perlinNoiseMap[x,y] * heightMultiplier;

                vertices[vertIndex] = new Vector3(x, height, y);
                uvs[vertIndex] = new Vector2((float)x / width, (float)y / depth);

                if (x < width - 1 && y < depth - 1)
                {

                    // C ------ D
                    // | \      |
                    // |   \    |
                    // |    \   |
                    // |      \ |
                    // A ------ B

                    triangles[triIndex + 0] = vertIndex; // A
                    // because the Point C is on the next row, we have to skip all Points on the A's row, therefor skip "width" times
                    triangles[triIndex + 1] = vertIndex + width; // C
                    triangles[triIndex + 2] = vertIndex + 1; // B

                    triangles[triIndex + 3] = vertIndex + 1; // B
                    triangles[triIndex + 4] = vertIndex + width; // C 
                    triangles[triIndex + 5] = vertIndex + width + 1; // D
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




        Texture2D texture = new Texture2D(width, depth);
        Color[] colorMap = new Color[width * depth];
        for(int x = 0; x < width; x++)
        {
            for(int y = 0; y < depth; y++)
            {
                float currentHeight = perlinNoiseMap[x,y];
                Color terrainColor = colorGradient.Evaluate(currentHeight);

                // End color of water is now calculated with Shader
                colorMap[y * width + x] = terrainColor;
            }
        }

        // texture.wrapMode = TextureWrapMode.Clamp;
        // texture.filterMode = FilterMode.Bilinear;

        texture.SetPixels(colorMap);
        texture.Apply();

        // meshRenderer.sharedMaterial.mainTexture = texture;

        // Pass the water height to the shader
        meshRenderer.sharedMaterial.SetTexture("_MainTex", texture);
        // the following line does not work -> gradient has to be set on the shaderGraph
        // meshRenderer.sharedMaterial.SetGradient("_DepthWaterGradient", DepthWaterGradient);
        meshRenderer.sharedMaterial.SetFloat("_WaterLevel", waterHeight);
    }

}
