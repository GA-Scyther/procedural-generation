using Mono.Cecil;
using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditorInternal;
using UnityEngine;

public class PoissonDisc
{

    public int attempts = 30;
    public int seed = 23;

    public int width = 32;
    public int height = 32;

    public float radius = 1f;

    private List<Vector2> _points;
    private List<Vector2> _active;
    private System.Random _rng;

    public PoissonDisc(int __atempts, int __seed, int __width, int __height, float __radius)
    {
        attempts = __atempts;
        seed = __seed;
        width = __width;
        height = __height;
        radius = __radius;
    }

    public void Init()
    {
        _rng = new System.Random(seed);

        _points = new List<Vector2>();
        _active = new List<Vector2>();

    }

    public void Generate()
    {
        float cellSize = radius / Mathf.Sqrt(2);
        int cols = Mathf.CeilToInt(width / cellSize);
        int rows = Mathf.CeilToInt(height / cellSize);
        int[,] grid = new int[cols, rows];
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                grid[x, y] = -1;
            }
        }


        Vector2 firstPoint = new Vector2((float)_rng.NextDouble() * width, (float)_rng.NextDouble() * height);
        _points.Add(firstPoint);
        _active.Add(firstPoint);
        grid[(int)(firstPoint.x / cellSize), (int)(firstPoint.y / cellSize)] = _points.Count - 1;
            



        while (_active.Count > 0)
        {
            int i = _rng.Next(_active.Count);
            Vector2 centre = _active[i];

            bool found = false;

            for (int a = 0; a < attempts; a++)
            {
                float angle = (float)_rng.NextDouble() * Mathf.PI * 2;
                float distance = radius + (float)_rng.NextDouble() * radius;

                Vector2 candidate = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                // Candidate is inside grid
                if (candidate.x > width || candidate.y > width || candidate.x < 0 || candidate.y < 0)
                {
                    continue;
                }

                if (CheckCandidate(candidate, cellSize, grid))
                {
                    _points.Add(candidate);
                    _active.Add(candidate);
                    grid[(int)(candidate.x / cellSize), (int)(candidate.y / cellSize)] = _points.Count - 1;

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                _active.RemoveAt(i);
            }
        }

    }


    private bool CheckCandidate(Vector2 candidate, float cellSize, int[,] grid)
    {
        int cX = (int)(candidate.x / cellSize);
        int cY = (int)(candidate.y / cellSize);

        for (int x = cX - 2; x < cX + 3; x++)
        {
            for (int y = cY - 2; y < cY + 3; y++)
            {
                if (x > width / cellSize || y > height / cellSize || x < 0 || y < 0)
                {
                    continue;
                }   

                int i = grid[x, y];
                if (i != -1 && Vector2.Distance(_points[i], candidate) < radius)
                {
                    return false;
                }
            }
        }
        return true;
    }



    public List<Vector2> GetPoints()
    {
        return _points;
    }
}
