using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using static World;

public class WorldGen : MonoBehaviour
{

    private World world;
    private PoissonDisc poissonDisc;

    public int _size = 32;
    public int _seed = 23;
    public float _scale = 50;
    public float _heightScale = 5;

    [Range(0, 10)] public int _collisionLod = 0;

    public int _octaveQuantity = 6;
    public float _persistance = 0.5f;
    public float _lacunarity = 2f;

    public AnimationCurve _fallofCurve;

    public bool _pointTexture = false;

    [Range(1f, 20f)] public float _radius = 3.5f;
    public int _tries = 30;
    [Range(0f, 1f)] public float _minHeight = 0f, _maxHeight = 1;

    public MeshRenderer _meshRenderer;
    public MeshFilter _meshFilter;
    public MeshCollider _meshCollidier;

    public LSystemGenerator _treeGenerator;

    public World.TileType[] _tileTypes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnValidate()
    {
    }

    [ContextMenu("Generate")]
    public void Generate()
    {
        World.CombinedWorldData combinedWorldData = GenerateWorld(_size, _seed, _octaveQuantity, _persistance, _lacunarity, _scale, _heightScale, _collisionLod, _fallofCurve, _tileTypes);
        _meshFilter.sharedMesh = combinedWorldData.meshData.GetMesh();
        Texture2D texture = combinedWorldData.meshData.GetTexture();
        if (_pointTexture) texture.filterMode = FilterMode.Point;
        _meshRenderer.sharedMaterial.mainTexture = texture;
        _meshCollidier.sharedMesh = combinedWorldData.collisionData.GetMesh();

        ClearChildren();

        _treeGenerator.GenerateTreeMesh();


        Vector2[] points = PoissonGenerator();
        foreach (Vector2 point in points)
        {
            Vector3 vertex = combinedWorldData.meshData.verticies[Mathf.FloorToInt(point.y) * (int)_size + Mathf.FloorToInt(point.x)];
            if (vertex.y >= _minHeight * _heightScale && vertex.y <= _maxHeight * _heightScale)
            {
                Transform tree = Instantiate(_treeGenerator._treeStartTransform.gameObject, transform).transform;
                tree.position = new Vector3(point.x, vertex.y, point.y);
            }
        }
    }


    public void ClearChildren()
    {
        if (Application.isPlaying)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
        else
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }

    public World.CombinedWorldData GenerateWorld(int size, int seed, int octaveQuantity, float persistance, float lacunarity, float scale, float heightScale, int collisionLod, AnimationCurve fallofCurve, World.TileType[] tileTypes)
    {
        System.Random rng = new System.Random(seed);

        Vector2[] octaves = new Vector2[octaveQuantity];
        for (int i = 0; i < octaveQuantity; i++)
        {
            octaves[i] = new Vector2(rng.Next(-1000, 1000), rng.Next(-1000, 1000));
        }

        world = new World(size, seed, octaves, persistance, lacunarity, scale, heightScale, fallofCurve, tileTypes);

        World.CombinedWorldData worldData = world.GenerateWorld(collisionLod,  true);

        return worldData;
    }


    public Vector2[] PoissonGenerator()
    {
        poissonDisc = new PoissonDisc(_tries, _seed, (int)_size, (int)_size, _radius);

        poissonDisc.Init();
        poissonDisc.Generate();
        List<Vector2> points = poissonDisc.GetPoints();

        return points.ToArray();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
