using UnityEngine;

public class PathGenerator : MonoBehaviour
{
    public Terrain terrain;
    public Texture2D roadTexture;
    public int pathWidth = 5;
    public float pathHeight = 0.05f;
    public float pathScale = 10f;

    void Start()
    {
        GeneratePaths();
    }

    void GeneratePaths()
    {
        TerrainData terrainData = terrain.terrainData;
        float[,] heights = terrainData.GetHeights(0, 0, terrainData.heightmapResolution, terrainData.heightmapResolution);

        for (int x = 0; x < terrainData.heightmapResolution; x++)
        {
            for (int z = 0; z < terrainData.heightmapResolution; z++)
            {
                if (Mathf.PerlinNoise(x / pathScale, z / pathScale) > 0.8f)
                {
                    for (int w = -pathWidth / 2; w < pathWidth / 2; w++)
                    {
                        if (x + w >= 0 && x + w < terrainData.heightmapResolution)
                        {
                            heights[x + w, z] = pathHeight;
                        }
                    }
                }
            }
        }

        terrainData.SetHeights(0, 0, heights);
        PaintPaths();
    }

    void PaintPaths()
    {
        
    }
}
