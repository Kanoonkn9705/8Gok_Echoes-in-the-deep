using UnityEngine;

public class ZoneGenerator : MonoBehaviour
{
    [Header("Zone Settings")]
    public int width = 9;
    public int height = 9;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject potionPrefab;
    public GameObject enemyPrefab;
    public GameObject exitPrefab;

    [Range(0f, 1f)] public float innerWallChance = 0.2f;
    public bool addExitsOnAllSides = true;

    [HideInInspector] public Identity[,] mapData;
    [HideInInspector] public Vector2Int zoneIndex;

    private OOPMapGenerator mapGenerator;
    private int globalOffsetX;
    private int globalOffsetY;

    public void GenerateZone(bool hasExit)
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        mapData = new Identity[width, height];
        mapGenerator = FindFirstObjectByType<OOPMapGenerator>();

        // Compute this zone's offset inside the global map
        globalOffsetX = zoneIndex.x * width;
        globalOffsetY = zoneIndex.y * height;

        CreateFloors();
        CreateWalls();
        if (addExitsOnAllSides) CreateSideExits();
        PlacePotions(2);

        if (!(zoneIndex.x == 0 && zoneIndex.y == 0))
            PlaceEnemies(Random.Range(1, 3));

        if (hasExit) CreateLevelExit();
    }

    private void CreateFloors()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                Instantiate(floorPrefab, transform.position + new Vector3(x, y, 1), Quaternion.identity, transform);
    }

    private void CreateWalls()
    {
        int midX = width / 2, midY = height / 2;
        bool[,] safe = new bool[width, height];
        MarkSafe(midX, midY, safe);

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                bool edge = (x == 0 || y == 0 || x == width - 1 || y == height - 1);
                if ((edge && !safe[x, y]) || (!edge && !safe[x, y] && Random.value < innerWallChance))
                    CreateWall(x, y);
            }
    }

    private void MarkSafe(int midX, int midY, bool[,] safe)
    {
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = 0; dy <= 1; dy++)
            {
                SafeMark(midX + dx, height - 1 - dy, safe);
                SafeMark(midX + dx, dy, safe);
            }

        for (int dy = -1; dy <= 1; dy++)
            for (int dx = 0; dx <= 1; dx++)
            {
                SafeMark(width - 1 - dx, midY + dy, safe);
                SafeMark(dx, midY + dy, safe);
            }
    }

    private void SafeMark(int x, int y, bool[,] safe)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
            safe[x, y] = true;
    }

    private void CreateWall(int x, int y)
    {
        var wall = Instantiate(wallPrefab, transform.position + new Vector3(x, y, 0), Quaternion.identity, transform);
        var id = wall.GetComponent<Identity>();
        int gx = globalOffsetX + x;
        int gy = globalOffsetY + y;

        id.positionX = gx;
        id.positionY = gy;
        id.mapGenerator = mapGenerator;
        mapGenerator.RegisterObject(id, gx, gy);
        mapData[x, y] = id;
    }

    private void CreateSideExits()
    {
        int midX = width / 2;
        int midY = height / 2;
        RemoveWallAt(midX, height - 1);
        RemoveWallAt(midX, 0);
        RemoveWallAt(0, midY);
        RemoveWallAt(width - 1, midY);
    }

    private void RemoveWallAt(int x, int y)
    {
        if (InBounds(x, y) && mapData[x, y] != null)
        {
            mapGenerator.ClearObject(globalOffsetX + x, globalOffsetY + y);
            Destroy(mapData[x, y].gameObject);
            mapData[x, y] = null;
        }
    }

    private void PlacePotions(int count)
    {
        for (int i = 0; i < count; i++)
        {
            int x = Random.Range(1, width - 1);
            int y = Random.Range(1, height - 1);
            if (mapData[x, y] != null) continue;

            var potion = Instantiate(potionPrefab, transform.position + new Vector3(x, y, 0), Quaternion.identity, transform);
            var id = potion.GetComponent<Identity>();
            int gx = globalOffsetX + x;
            int gy = globalOffsetY + y;
            id.positionX = gx;
            id.positionY = gy;
            id.mapGenerator = mapGenerator;
            mapGenerator.RegisterObject(id, gx, gy);
            mapData[x, y] = id;
        }
    }

    private void PlaceEnemies(int count)
    {
        if (!enemyPrefab) return;

        for (int i = 0; i < count; i++)
        {
            int x = Random.Range(1, width - 1);
            int y = Random.Range(1, height - 1);
            if (mapData[x, y] != null) continue;

            var enemy = Instantiate(enemyPrefab, transform.position + new Vector3(x, y, 0), Quaternion.identity, transform);
            var id = enemy.GetComponent<Identity>();
            int gx = globalOffsetX + x;
            int gy = globalOffsetY + y;
            id.positionX = gx;
            id.positionY = gy;
            id.mapGenerator = mapGenerator;
            mapGenerator.RegisterObject(id, gx, gy);
            mapData[x, y] = id;
        }
    }

    private void CreateLevelExit()
    {
        int x = width / 2;
        int y = height / 2;

        var exit = Instantiate(exitPrefab, transform.position + new Vector3(x, y, 0), Quaternion.identity, transform);
        var id = exit.GetComponent<Identity>();
        int gx = globalOffsetX + x;
        int gy = globalOffsetY + y;
        id.positionX = gx;
        id.positionY = gy;
        id.mapGenerator = mapGenerator;
        mapGenerator.RegisterObject(id, gx, gy);
        mapData[x, y] = id;
    }

    private bool InBounds(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    public Identity GetMapData(int x, int y)
    {
        return InBounds(x, y) ? mapData[x, y] : null;
    }
}
