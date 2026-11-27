using BinarySpacePartition;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;


public class BPSGenerator : MonoBehaviour
{
    BinarySpacePartitionBase _bspBase;

    [Min(0)] public int splits = 3;

    public int seed = 23;

    [Min(0)] public int sizeX = 64;
    [Min(0)] public int sizeY = 64;

    public int minRegionSize = 4;
    public int minRoomSize = 2;


    public bool rooms = true;
    public bool corridors = true;
    public bool regions = false;
    public bool startEnd = false;

    public Color roomColor = new Color(1, 1, 1, 1);
    public Color corridorColor = new Color(1, 1, 1, 1);
    public Color regionColor = new Color(1, 1, 1, 1);
    public Color startColor = new Color(1, 1, 1, 1);
    public Color endColor = new Color(1, 1, 1, 1);

    public MeshRenderer meshRender;

    private int furthestRoomIndex;

    [ContextMenu("Generate")]
    public void Generate()
    {
        _bspBase = new(splits, sizeX, sizeY, minRoomSize, minRegionSize, seed);

        _bspBase.Init();
        _bspBase.Generate();
        _bspBase.GenerateRooms();
        _bspBase.GenerateCorridors();

        furthestRoomIndex = _bspBase.FindFurtherestRoom(0);

        meshRender.sharedMaterial.mainTexture = TextureGenerator.TextureFromMatrix(_bspBase.GetTiles(), 1, Color.white, Color.black);
    }

    void DrawRect(RectInt rect)
    {
        Gizmos.DrawWireCube(new Vector3(rect.center.x, rect.center.y, 0.01f), new Vector3(rect.size.x, rect.size.y, 0.01f));
    }

    void DrawCorridor(BSPCorridor corridor)
    {
        Vector2Int path = corridor.end - corridor.start;

        Gizmos.DrawLine(new(corridor.start.x + (0.5f), corridor.start.y + (0.5f), 0.01f) ,new(corridor.start.x + path.x + (0.5f), corridor.start.y + (0.5f), 0.01f));
        Gizmos.DrawLine(new(corridor.start.x + path.x + (0.5f), corridor.start.y + (0.5f), 0.01f), new(corridor.start.x + path.x + (0.5f), corridor.start.y + path.y + (0.5f), 0.01f));
    }

    private void OnDrawGizmos()
    {

        if ( _bspBase != null  && splits <= _bspBase.splits)
        {
            if (rooms)
            {
                Gizmos.color = roomColor;
                foreach (RectInt room in _bspBase.GetRooms())
                {
                    DrawRect(room);
                }
            }

            if (regions)
            {
                Gizmos.color = regionColor;
                foreach (RectInt region in _bspBase.GetRegions(splits))
                {
                    DrawRect(region);
                }
            }

            if (corridors)
            {
                Gizmos.color = corridorColor;
                foreach (BSPCorridor corridor in _bspBase.GetCorridors())
                {
                    DrawCorridor(corridor);
                }
            }

            if (startEnd)
            {
                Gizmos.color = startColor;
                Vector2 mid = _bspBase.GetRooms()[0].center;
                Gizmos.DrawSphere(new(mid.x, mid.y, 0.01f), 1f);

                Gizmos.color = endColor;
                mid = _bspBase.GetRooms()[furthestRoomIndex].center;
                Gizmos.DrawSphere(new(mid.x, mid.y, 0.01f), 1f);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
