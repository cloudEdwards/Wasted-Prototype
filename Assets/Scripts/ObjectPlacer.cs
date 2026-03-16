using UnityEngine;
using System.Collections.Generic;

public class ObjectPlacer : MonoBehaviour
{
    [System.Serializable]
    public class PlacementSettings
    {
        public GameObject[] prefabs;
        public int totalCount = 50;
        public int clustersCount = 5;
        public float clusterRadius = 20f;
        public float minObjectSpacing = 2f;
        public float maxSlopeAngle = 30f;
        public float maxHeight = 100f; // Only used for buildings
        [Range(0f, 1f)]
        public float terrainMargin = 0.05f; // % of terrain size to use as margin
    }

    public PlacementSettings buildingSettings;
    public PlacementSettings plantSettings;
    public Terrain terrain;
    
    private TerrainData terrainData;
    private Vector3 terrainSize;
    private List<Vector3> placedPositions = new List<Vector3>();

    void Start()
    {
        if (terrain == null)
        {
            Debug.LogError("Terrain reference is missing!");
            return;
        }
    }

    public void BeginObjectPlacement()
    {
        foreach(Transform child in transform)
        {
            DestroyImmediate(child.gameObject);
        }

        terrainData = terrain.terrainData;
        terrainSize = terrainData.size;
        PlaceObjectClusters(buildingSettings, true);
        PlaceObjectClusters(plantSettings, false);
    }

    void PlaceObjectClusters(PlacementSettings settings, bool isBuilding)
    {
        // Calculate margins
        float marginX = terrainSize.x * settings.terrainMargin;
        float marginZ = terrainSize.z * settings.terrainMargin;
        
        // Generate cluster centers
        List<Vector2> clusterCenters = new List<Vector2>();
        for (int i = 0; i < settings.clustersCount; i++)
        {
            Vector2 clusterCenter = new Vector2(
                Random.Range(marginX, terrainSize.x - marginX),
                Random.Range(marginZ, terrainSize.z - marginZ)
            );
            clusterCenters.Add(clusterCenter);
        }

        // Place objects in clusters
        int objectsPerCluster = settings.totalCount / settings.clustersCount;
        foreach (Vector2 clusterCenter in clusterCenters)
        {
            for (int i = 0; i < objectsPerCluster; i++)
            {
                TryPlaceObjectInCluster(clusterCenter, settings, isBuilding);
            }
        }
    }

    bool TryPlaceObjectInCluster(Vector2 clusterCenter, PlacementSettings settings, bool isBuilding)
    {
        const int maxAttempts = 30;
        
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Generate position within cluster using gaussian distribution for more natural clustering
            float angle = Random.Range(0f, 360f);
            float distance = Random.Range(0f, settings.clusterRadius);
            distance = Mathf.Pow(distance / settings.clusterRadius, 0.5f) * settings.clusterRadius; // Square root for more even distribution
            
            Vector2 offset = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad) * distance,
                Mathf.Sin(angle * Mathf.Deg2Rad) * distance
            );
            
            Vector3 position = new Vector3(
                clusterCenter.x + offset.x,
                0f,
                clusterCenter.y + offset.y
            );

            if (IsValidPlacement(position, settings, isBuilding))
            {
                PlaceObject(position, settings);
                return true;
            }
        }
        
        return false;
    }

    bool IsValidPlacement(Vector3 position, PlacementSettings settings, bool isBuilding)
    {
        // Check terrain bounds with margin
        float marginX = terrainSize.x * settings.terrainMargin;
        float marginZ = terrainSize.z * settings.terrainMargin;
        
        if (position.x < marginX || position.x > terrainSize.x - marginX ||
            position.z < marginZ || position.z > terrainSize.z - marginZ)
        {
            return false;
        }

        // Check height
        if (isBuilding && position.y > settings.maxHeight)
        {
            return false;
        }

        // Check slope
        Vector3 normal = terrainData.GetInterpolatedNormal(
            position.x / terrainSize.x,
            position.z / terrainSize.z
        );
        float slope = Vector3.Angle(normal, Vector3.up);
        if (slope > settings.maxSlopeAngle)
        {
            return false;
        }

        // Check overlap with other objects
        foreach (Vector3 placedPosition in placedPositions)
        {
            if (Vector3.Distance(position, placedPosition) < settings.minObjectSpacing)
            {
                return false;
            }
        }

        return true;
    }

    void PlaceObject(Vector3 position, PlacementSettings settings)
    {
        // Sample exact height at position
        float height = terrain.SampleHeight(position);
        position.y = height;

        // Select random prefab
        GameObject prefab = settings.prefabs[Random.Range(0, settings.prefabs.Length)];
        
        // Create object with random rotation around Y axis
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        GameObject instance = Instantiate(prefab, position, rotation);
        instance.transform.SetParent(transform);

        // Adjust position to ensure base is at or below terrain
        Bounds bounds = GetObjectBounds(instance);
        float bottomOffset = bounds.center.y - bounds.min.y;

        instance.transform.position = new Vector3(
            position.x,
            height - (bottomOffset / 2),
            position.z
        );

        // Record position for overlap checking
        placedPositions.Add(position);
    }

    Bounds GetObjectBounds(GameObject obj)
    {
        Bounds bounds = new Bounds(obj.transform.position, Vector3.zero);
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }
        
        return bounds;
    }
}