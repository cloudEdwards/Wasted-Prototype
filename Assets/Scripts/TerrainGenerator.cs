using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class TerrainGenerator : MonoBehaviour
{
    public Terrain terrain;
    public ObjectPlacer objectPlacer;

    [Header("Terrain Settings")]
    public int resolution = 256;
    public float scale = 20f;
    public float heightMultiplier = 50f;
    
    [Header("Base Terrain")]
    public float baseNoiseScale = 50f;
    public float baseNoiseStrength = 1f;
    public Vector2 baseNoiseOffset;
    
    [Header("Biome Control")]
    public float plainsThreshold = 0.3f;
    public float hillsThreshold = 0.6f;
    public float mountainThreshold = 0.8f;
    public float plateauHeight = 0.7f;
    public float plateauNoiseScale = 40f;
    public float plateauBlend = 0.3f;
    
    [Header("Details")]
    public float detailNoiseScale = 20f;
    public float detailNoiseStrength = 0.3f;
    
    [Header("Ridges and Cliffs")]
    public float ridgeNoiseScale = 30f;
    public float ridgeNoiseStrength = 0.5f;
    public float cliffThreshold = 0.6f;
    public int terraceSteps = 5;
    
    [Header("Voronoi Settings")]
    public int voronoiPoints = 20;
    public float voronoiInfluence = 0.3f;
    public float voronoiSharpness = 2f;
    
    [Header("Erosion")]
    public float erosionStrength = 0.3f;
    public int erosionIterations = 3;
    
    private TerrainData terrainData;
    private Vector2[] voronoiPoints2D;
    
    private void Start() {
        GenerateTerrain();
    }


    void OnEnable()
    {
        if (terrain == null)
        {
            terrain = gameObject.AddComponent<Terrain>();
            terrainData = new TerrainData();
            terrain.terrainData = terrainData;
        }
        terrainData = terrain.terrainData;
        GenerateVoronoiPoints();
    }
    
    private void GenerateVoronoiPoints()
    {
        voronoiPoints2D = new Vector2[voronoiPoints];
        for (int i = 0; i < voronoiPoints; i++)
        {
            voronoiPoints2D[i] = new Vector2(
                Random.Range(0f, 1f),
                Random.Range(0f, 1f)
            );
        }
    }
    
    private float GetVoronoiValue(float x, float y)
    {
        float minDist1 = float.MaxValue;
        float minDist2 = float.MaxValue;
        
        Vector2 point = new Vector2(x, y);
        
        foreach (Vector2 voronoiPoint in voronoiPoints2D)
        {
            float dist = Vector2.Distance(point, voronoiPoint);
            if (dist < minDist1)
            {
                minDist2 = minDist1;
                minDist1 = dist;
            }
            else if (dist < minDist2)
            {
                minDist2 = dist;
            }
        }
        
        // Calculate difference between two closest points for cell edges
        float value = (minDist2 - minDist1);
        return Mathf.Pow(value, voronoiSharpness);
    }
    
    public void GenerateTerrain()
    {
        terrainData.heightmapResolution = resolution;
        terrainData.size = new Vector3(scale, heightMultiplier, scale);
        
        float[,] heightMap = new float[resolution, resolution];
        
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = (float)x / resolution;
                float ny = (float)y / resolution;
                
                // Base terrain with multiple frequencies
                float sampleX = x * baseNoiseScale / resolution + baseNoiseOffset.x;
                float sampleY = y * baseNoiseScale / resolution + baseNoiseOffset.y;
                float noise = Mathf.PerlinNoise(sampleX, sampleY);
                
                // Add detail layer
                float detailX = x * detailNoiseScale / resolution;
                float detailY = y * detailNoiseScale / resolution;
                float detail = Mathf.PerlinNoise(detailX, detailY) * detailNoiseStrength;
                
                // Generate Voronoi features
                float voronoiValue = GetVoronoiValue(nx, ny) * voronoiInfluence;
                
                // Add ridges
                float ridgeX = x * ridgeNoiseScale / resolution;
                float ridgeY = y * ridgeNoiseScale / resolution;
                float ridge = Mathf.Abs(Mathf.PerlinNoise(ridgeX, ridgeY) - 0.5f) * 2;
                ridge = Mathf.Pow(ridge, 2) * ridgeNoiseStrength;
                
                // Generate plateaus
                float plateauNoise = Mathf.PerlinNoise(
                    x * plateauNoiseScale / resolution,
                    y * plateauNoiseScale / resolution
                );
                float plateauMask = Mathf.SmoothStep(0, 1, plateauNoise);
                
                // Combine base heights
                float height = noise * baseNoiseStrength + detail + ridge + voronoiValue;
                
                // Apply biome-specific modifications
                if (height < plainsThreshold)
                {
                    // Flatten for plains
                    height = Mathf.Lerp(height, plainsThreshold * 0.8f, 0.7f);
                }
                else if (height < hillsThreshold)
                {
                    // Gentle hills
                    height = Mathf.Lerp(height, height * 1.2f, 0.3f);
                }
                else if (plateauMask > 0.7f && height > hillsThreshold)
                {
                    // Create plateaus
                    height = Mathf.Lerp(height, plateauHeight, plateauMask * plateauBlend);
                }
                else if (height > mountainThreshold)
                {
                    // Enhance mountains
                    height = height * 1.5f;
                    
                    // Create terraces/cliffs
                    if (height > cliffThreshold)
                    {
                        float step = Mathf.Floor(height * terraceSteps) / terraceSteps;
                        height = Mathf.Lerp(height, step, 0.6f);
                    }
                }
                
                heightMap[y, x] = height;
            }
        }
        
        // Apply thermal erosion
        for (int i = 0; i < erosionIterations; i++)
        {
            heightMap = ApplyThermalErosion(heightMap);
        }
        
        // Normalize heights
        NormalizeHeightMap(heightMap);
        
        // Apply to terrain
        terrainData.SetHeights(0, 0, heightMap);

        objectPlacer.BeginObjectPlacement();
    }
    
    private float[,] ApplyThermalErosion(float[,] heightMap)
    {
        float[,] erodedMap = (float[,])heightMap.Clone();
        
        for (int y = 1; y < resolution - 1; y++)
        {
            for (int x = 1; x < resolution - 1; x++)
            {
                float currentHeight = heightMap[y, x];
                
                // Check neighbors
                float[] neighbors = new float[]
                {
                    heightMap[y-1, x],  // North
                    heightMap[y+1, x],  // South
                    heightMap[y, x-1],  // West
                    heightMap[y, x+1]   // East
                };
                
                foreach (float neighborHeight in neighbors)
                {
                    float heightDiff = currentHeight - neighborHeight;
                    if (heightDiff > erosionStrength)
                    {
                        float erosionAmount = heightDiff * 0.5f;
                        erodedMap[y, x] -= erosionAmount;
                    }
                }
            }
        }
        
        return erodedMap;
    }
    
    private void NormalizeHeightMap(float[,] heightMap)
    {
        float minHeight = float.MaxValue;
        float maxHeight = float.MinValue;
        
        // Find min and max heights
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                minHeight = Mathf.Min(minHeight, heightMap[y, x]);
                maxHeight = Mathf.Max(maxHeight, heightMap[y, x]);
            }
        }
        
        // Normalize
        float heightRange = maxHeight - minHeight;
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                heightMap[y, x] = (heightMap[y, x] - minHeight) / heightRange;
            }
        }
    }
}