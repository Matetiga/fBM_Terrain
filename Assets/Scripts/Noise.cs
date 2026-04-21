using UnityEngine;

public static class Noise
{
    public static float[,] GeneratePerlinNoise(int width, int depth, int seed, float scale, int octaves, float persistance,
            float lacunarity, Vector2 offset)
    {
        float[,] noiseMap = new float[width, depth];
        System.Random rng = new System.Random(seed);
        Vector2[] octaveOffset = new Vector2[octaves];

        for (int i = 0; i < octaves; i++)
        {
            // offset is added to each octave in order to change the coordinates on the Perlin Noise Map
            float octaveX = rng.Next(-10000, 10000) + offset.x;
            float octaveY = rng.Next(-10000, 10000) + offset.y;
            octaveOffset[i] = new Vector2(octaveX, octaveY);
        }
        if (scale <= 0) scale = 0.0001f;

        // initialise with extreme values
        float maxNoiseValue = -100000f;
        float minNoiseValue = 100000f;


        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < depth; y++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;

                for (int i = 0; i < octaves; i++)
                {

                    float xCoord = (x + octaveOffset[i].x) / scale * frequency;
                    float yCoord = (y + octaveOffset[i].y) / scale * frequency;

                    // this allows to create peaks and valleys 
                    float perlinValue = Mathf.PerlinNoise(xCoord, yCoord) * 2 - 1; // from -1 to 1
                    noiseHeight += perlinValue * amplitude;

                    amplitude *= persistance;
                    frequency *= lacunarity;
                }

                // the extreme values will then be reduced with the actual max/min values
                if (noiseHeight > maxNoiseValue) maxNoiseValue = noiseHeight;
                else if (noiseHeight < minNoiseValue) minNoiseValue = noiseHeight;

                noiseMap[x, y] = noiseHeight;
            }
        }

        // Normalising noiseMap (range: 0 to 1)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < depth; y++)
            {
                noiseMap[x, y] = Mathf.InverseLerp(minNoiseValue, maxNoiseValue, noiseMap[x, y]);

            }
        }
        return noiseMap;

    }
}
