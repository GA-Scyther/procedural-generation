
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Final
{
    public class UIHook : MonoBehaviour
    {
        public Game game;

        public Canvas canvas;

        public TMP_InputField seed;
        public TMP_InputField size;
        public TMP_InputField height;

        public void GetValues()
        {
            game.seed = int.Parse(seed.text);
            game.worldSize = int.Parse(size.text);
            game.worldHeight = int.Parse(height.text);
        }

        public void Generate()
        {
            canvas.enabled = false;
            GetValues();

            game.TestTerrainGeneration();
        }
    }
}
