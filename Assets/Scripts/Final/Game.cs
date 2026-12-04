using System.Collections.Generic;
using UnityEngine;

namespace Final
{
    public class Game : MonoBehaviour
    {

        public GameObject waterPrefab;

        public Player player;
        public TerrainGenerator terrainGenerator;

        public Textures textures;


        public World world;
        public PoissonDisc poissonDisc;


        public GameObject water;


        // Testing Variables
        public int seed = 23;
        public int worldSize = 10;
        public int worldHeight = 3;
        public bool addWater = false;

        public WorldGenerationSettings worldGenerationSettings;

        private void Start()
        {
            //TestTerrainGeneration();
            player.GetComponent<FPSController>().enabled = false;
        }

        public void CreateTree(Vector3Int pos)
        {
            world.SetBlock(pos.x, pos.y, pos.z, 5);
            pos += Vector3Int.up;
            world.SetBlock(pos.x, pos.y, pos.z, 5);
            pos += Vector3Int.up;
            world.SetBlock(pos.x, pos.y, pos.z, 5);
            pos += Vector3Int.up;
            world.SetBlock(pos.x, pos.y, pos.z, 5);


            world.SetBlock(pos.x + 1, pos.y, pos.z, 6);
            world.SetBlock(pos.x - 1, pos.y, pos.z, 6);
            world.SetBlock(pos.x, pos.y, pos.z + 1, 6);
            world.SetBlock(pos.x, pos.y, pos.z - 1, 6);


            world.SetBlock(pos.x + 1, pos.y, pos.z + 1, 6);
            world.SetBlock(pos.x + 1, pos.y, pos.z - 1, 6);
            world.SetBlock(pos.x - 1, pos.y, pos.z + 1, 6);
            world.SetBlock(pos.x - 1, pos.y, pos.z - 1, 6);

            world.SetBlock(pos.x + 2, pos.y, pos.z, 6);
            world.SetBlock(pos.x - 2, pos.y, pos.z, 6);
            world.SetBlock(pos.x, pos.y, pos.z + 2, 6);
            world.SetBlock(pos.x, pos.y, pos.z - 2, 6);

            world.SetBlock(pos.x, pos.y + 1, pos.z, 5);

            world.SetBlock(pos.x, pos.y + 2, pos.z, 6);

            world.SetBlock(pos.x + 1, pos.y + 1, pos.z, 6);
            world.SetBlock(pos.x - 1, pos.y + 1, pos.z, 6);
            world.SetBlock(pos.x, pos.y + 1, pos.z + 1, 6);
            world.SetBlock(pos.x, pos.y + 1, pos.z - 1, 6);
        }

        [ContextMenu("Test Terrain Generation")]
        public void TestTerrainGeneration()
        {
            textures.GenerateDictionary();
            world = new World(seed, worldSize, worldHeight)
            {
                worldGenerationSettings = worldGenerationSettings
            };

            world.InitAllChunks(0);

            world.Generate();

            poissonDisc = new PoissonDisc(worldGenerationSettings.attempts, seed, world.fullWorldSize, world.fullWorldSize, worldGenerationSettings.radius);

            poissonDisc.Init();
            poissonDisc.Generate();

            List<Vector2> points = poissonDisc.GetPoints();

            foreach (Vector2 point in points)
            {
                bool found = false;
                Vector3Int pos = new((int)point.x, world.fullWorldHeight, (int)point.y);
                while (!found)
                {
                    Vector3Int checkPos = pos + Vector3Int.down;
                    if (world.GetBlock(checkPos.x, checkPos.y, checkPos.z) != 0)
                    {
                        CreateTree(pos);
                        found = true;
                    }
                    else
                    {
                        pos = checkPos;
                    }
                }
            }

            terrainGenerator.InstantiateWorld(world);

            if (addWater)
            {
                if (water != null) DestroyImmediate(water);
                water = GameObject.Instantiate(waterPrefab);
                water.transform.localScale = new Vector3(world.fullWorldSize, 1, world.fullWorldSize);
                water.transform.position = new Vector3(world.fullWorldSize / 2, worldGenerationSettings.waterLevel * world.fullWorldHeight, world.fullWorldSize / 2);
            }

            player.transform.position = (Vector3Int)world.GetSpawnPoint(world.WorldMiddle()) + Vector3.up;

            player.GetComponent<FPSController>().enabled = true;

            // Lock and hide mouse cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }
}
