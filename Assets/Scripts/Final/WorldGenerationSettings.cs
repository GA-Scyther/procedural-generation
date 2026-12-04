using System;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct VoxelLayer
{
    public byte id;
    public int startOffset;
    public int size;
}

[CreateAssetMenu(fileName = "WorldGenerationSettings", menuName = "Scriptable Objects/WorldGenerationSettings")]
public class WorldGenerationSettings : ScriptableObject
{
    [Header("Water")]
    [Range(0f, 1f)] public float waterLevel;

    [Header("Layers")]
    public VoxelLayer[] layers;

    // Height Layer Settings
    [Header("Base Height Map")]
    [Range(0f, 1f)] public float minimumHeight;
    [Range(0f, 1f)] public float maximumHeight;
    public float horizontalScale = 50f;
    public float verticalScale = 0.5f;
    [Space]
    public float lacunarity = 2f;
    public float persistance = 0.5f;
    public int octaves = 4;

    // Secondary Height Layer Settings
    [Header("Secondary Height Map")]
    public float horizontalScale2 = 200f;
    public float verticalScale2 = 2f;

    [Header("Cheese Caves")]
    [Range(0f, 1f)] public float minimumCheeseHeight;
    [Range(0f, 1f)] public float maximumCheeseHeight;
    public float horizontalCheeseScale = 50f;
    public float verticalCheeseScale = 0.5f;
    [Range(0f, 1f)] public float cheeseAirThreashold;

    [Header("Cellular Automata")]
    public bool cellularCaves = false;
    [Range(0f, 1f)] public float minimumCellularHeight;
    [Range(0f, 1f)] public float maximumCellularHeight;
    [Range(0f, 1f)] public float fillPercentage;
    public int passes;



    [Header("Trees")]
    public int attempts = 30;
    public float radius = 1f;
}
