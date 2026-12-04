using UnityEngine;

namespace Final
{
    public class Game : MonoBehaviour
    {

        public Player player;
        public TerrainGenerator terrainGenerator;

        public Textures textures;


        public World world;


        [ContextMenu("Test Terrain Generation")]
        public void TestTerrainGeneration()
        {
            world = new World();

            world.InitAllChunks();

            terrainGenerator.InstantiateWorld(world);
        }

    }
}
