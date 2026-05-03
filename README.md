# Terrain Generator (Unity)

This project generates a procedural terrain mesh and a matching water mesh at runtime.

## Techniques Used For Terrain Generation
A 2D height map is created using layered Perlin noise (`Noise.GeneratePerlinNoise`).

Key terrain controls exposed in the inspector:
- `width`, `depth`: terrain resolution
- `heightMultiplier`: vertical exaggeration
- `noiseScale`, `octave`, `persistance`, `lacunarity`, `seed`, `offset`: noise shape and randomness
- `autoUpdate`: live mesh regeneration in `OnValidate`
Most common values found in literature for lacunarity (frequency multiplier) and persitance (amplitude dampner) are 2.0 and 0.5 correspondingly
## Noise Function

Noise is implemented in `Assets/Scripts/Noise.cs` using fractal Brownian motion (fBm)-style Perlin layering:

- Base function: `Mathf.PerlinNoise(x, y)`
- Multiple octaves are summed
- Each octave changes:
  - `amplitude *= persistance`
  - `frequency *= lacunarity`
- A seeded random offset per octave avoids repetitive patterns and enables deterministic generation.

After accumulation, the raw noise values are normalized with `Mathf.InverseLerp(min, max, value)` so final heights are in `[0, 1]` before applying `heightMultiplier`.

In short:

- More octaves = more detail
- Higher lacunarity = faster frequency growth (finer features)
- Lower persistance = smoother higher-octave contribution
- `seed` + `offset` control reproducibility and sampled region

## Demonstration
![Terrain Image](images/Terrain.png)


