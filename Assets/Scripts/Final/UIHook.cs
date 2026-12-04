
using TMPro;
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
        public Toggle addWater;

        public Toggle cellularCaves;
        public Slider waterLevel;
        public Slider minimumHeight;
        public Slider maximumHeight;

        public Slider cellFill;
        public Slider cellMin;
        public Slider cellMax;


        public void GetValues()
        {
            game.seed = int.Parse(seed.text);
            game.worldSize = int.Parse(size.text);
            game.worldHeight = int.Parse(height.text);
            game.addWater = addWater.isOn;

            game.worldGenerationSettings.cellularCaves = cellularCaves.isOn;
            game.worldGenerationSettings.waterLevel = waterLevel.value;
            game.worldGenerationSettings.minimumHeight = minimumHeight.value;
            game.worldGenerationSettings.maximumHeight = maximumHeight.value;

            game.worldGenerationSettings.minimumCellularHeight = cellMin.value;
            game.worldGenerationSettings.maximumCellularHeight = cellMax.value;
            game.worldGenerationSettings.fillPercentage = cellFill.value;
        }

        public void Generate()
        {
            canvas.enabled = false;
            GetValues();

            game.TestTerrainGeneration();
        }
    }
}
