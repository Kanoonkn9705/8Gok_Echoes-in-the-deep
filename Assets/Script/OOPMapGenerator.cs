using UnityEngine;

public class OOPMapGenerator : MonoBehaviour
{
    [Header("Zone Settings")]
    public int zonesX = 3;
    public int zonesY = 3;
    public int zoneWidth = 9;
    public int zoneHeight = 9;

    [Header("Prefabs")]
    public GameObject zonePrefab;
    public GameObject wallPrefab;
    public GameObject outerWallPrefab;
    public OOPPlayer playerPrefab;

    private ZoneGenerator[,] zones;
    private Identity[,] mapData;

    private void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        if (!zonePrefab)
        {
            Debug.LogError("Zone Prefab missing!");
            return;
        }

        // Clear old map
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        zones = new ZoneGenerator[zonesX, zonesY];

        int totalWidth = zonesX * zoneWidth;
        int totalHeight = zonesY * zoneHeight;
        mapData = new Identity[totalWidth, totalHeight];

        // Pick random zone for exit
        int exitZoneX = Random.Range(0, zonesX);
        int exitZoneY = Random.Range(0, zonesY);
        Debug.Log($"Exit will spawn in zone ({exitZoneX}, {exitZoneY})");

        // Generate zones
        for (int x = 0; x < zonesX; x++)
        {
            for (int y = 0; y < zonesY; y++)
            {
                Vector3 zonePos = new Vector3(x * zoneWidth, y * zoneHeight, 0);
                var zoneObj = Instantiate(zonePrefab, zonePos, Quaternion.identity, transform);
                var zoneGen = zoneObj.GetComponent<ZoneGenerator>();

                bool hasExit = (x == exitZoneX && y == exitZoneY);
                zoneGen.zoneIndex = new Vector2Int(x, y);
                zoneGen.GenerateZone(hasExit);
                zones[x, y] = zoneGen;

                // Copy zone’s map into global map
                for (int i = 0; i < zoneGen.width; i++)
                {
                    for (int j = 0; j < zoneGen.height; j++)
                    {
                        Identity localObj = zoneGen.mapData[i, j];
                        if (localObj != null)
                        {
                            int gx = x * zoneGen.width + i;
                            int gy = y * zoneGen.height + j;
                            mapData[gx, gy] = localObj;
                        }
                    }
                }
            }
        }

        CreateOuterWalls();
        Invoke(nameof(SpawnPlayer), 0.05f);
    }

    private void CreateOuterWalls()
    {
        if (!outerWallPrefab)
        {
            Debug.LogError("Outer wall prefab not assigned!");
            return;
        }

        int w = mapData.GetLength(0);
        int h = mapData.GetLength(1);

        for (int x = 0; x < w; x++)
        {
            SpawnOuterWall(x, 0);
            SpawnOuterWall(x, h - 1);
        }

        for (int y = 0; y < h; y++)
        {
            SpawnOuterWall(0, y);
            SpawnOuterWall(w - 1, y);
        }
    }

    private void SpawnOuterWall(int x, int y)
    {
        if (x < 0 || y < 0 || x >= mapData.GetLength(0) || y >= mapData.GetLength(1))
            return;

        if (mapData[x, y] != null)
            return;

        var wall = Instantiate(outerWallPrefab, new Vector3(x, y, 0), Quaternion.identity, transform);
        var id = wall.GetComponent<Identity>();
        id.mapGenerator = this;
        id.positionX = x;
        id.positionY = y;
        mapData[x, y] = id;
    }

    // ✅ Guaranteed-safe player spawn
    private void SpawnPlayer()
    {
        if (!playerPrefab)
        {
            Debug.LogError("Player Prefab missing!");
            return;
        }

        ZoneGenerator startZone = zones[0, 0];
        Vector2Int safeGlobalPos = FindTrulyEmptyCell(startZone);

        // Clear leftover object on that tile
        Identity existing = GetMapData(safeGlobalPos.x, safeGlobalPos.y);
        if (existing != null)
        {
            Debug.LogWarning($"Spawn tile ({safeGlobalPos.x},{safeGlobalPos.y}) had {existing.name}, clearing it.");
            Destroy(existing.gameObject);
            ClearObject(safeGlobalPos.x, safeGlobalPos.y);
        }

        Vector3 spawnPos = new Vector3(safeGlobalPos.x, safeGlobalPos.y, 0);

        OOPPlayer player = Object.FindFirstObjectByType<OOPPlayer>();
        if (player == null)
            player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);

        player.mapGenerator = this;
        player.positionX = safeGlobalPos.x;
        player.positionY = safeGlobalPos.y;

        // Move camera to player
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(spawnPos.x, spawnPos.y, -10);
            if (cam.TryGetComponent(out CameraFollow follow))
                follow.target = player.transform;
        }

        RegisterObject(player, player.positionX, player.positionY);
        Debug.Log($"✅ Player spawned safely at {safeGlobalPos.x},{safeGlobalPos.y}");
    }

    // ✅ Finds guaranteed empty tile in start zone
    private Vector2Int FindTrulyEmptyCell(ZoneGenerator zone)
    {
        int startGX = zone.zoneIndex.x * zone.width;
        int startGY = zone.zoneIndex.y * zone.height;

        for (int tries = 0; tries < 200; tries++)
        {
            // Prefer near center
            int lx = Random.Range(zone.width / 3, zone.width * 2 / 3);
            int ly = Random.Range(zone.height / 3, zone.height * 2 / 3);

            int gx = startGX + lx;
            int gy = startGY + ly;

            if (mapData[gx, gy] == null)
                return new Vector2Int(gx, gy);
        }

        // fallback to absolute center
        return new Vector2Int(startGX + zone.width / 2, startGY + zone.height / 2);
    }

    public void RegisterObject(Identity obj, int x, int y)
    {
        if (InBounds(x, y))
            mapData[x, y] = obj;
    }

    public void ClearObject(int x, int y)
    {
        if (InBounds(x, y))
            mapData[x, y] = null;
    }

    public Identity GetMapData(int x, int y)
    {
        return (x >= 0 && y >= 0 && x < mapData.GetLength(0) && y < mapData.GetLength(1))
            ? mapData[x, y]
            : null;
    }

    public bool InBounds(int x, int y)
    {
        return mapData != null && x >= 0 && y >= 0 &&
               x < mapData.GetLength(0) && y < mapData.GetLength(1);
    }
}
