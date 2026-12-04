using System;
using System.Collections.Generic;
using Unity.Mathematics;

public class Cave2
{
    // Wall = 1, Empty = 0
    private int[,] _matrix;
    private int _fillPercentage;

    private byte[,] _tileMap;

    private int _seed;
    private System.Random _rng;

    public Cave2(int size, int fillPercentage, int seed)
    {
        _matrix = new int[size, size];
        _fillPercentage = fillPercentage;

        _tileMap = new byte[size, size];

        _seed = seed;
        _rng = new System.Random(_seed);
    }

    // Get Cell Neighbours
    public int CountWallNeighbours(int x, int y)
    {
        //int count = 0;

        //// Y - 1
        //count += _matrix[x - 1, y - 1];
        //count += _matrix[x, y - 1];
        //count += _matrix[x + 1, y - 1];

        //// Y
        //count += _matrix[x - 1, y];
        //count += _matrix[x + 1, y];

        //// Y + 1
        //count += _matrix[x - 1, y + 1];
        //count += _matrix[x, y + 1];
        //count += _matrix[x + 1, y + 1];


        int count = -_matrix[x, y];

        for (int oX = -1; oX < 2; oX++)
        {
            for (int oY = -1; oY < 2; oY++)
            {
                count += _matrix[x + oX, y + oY];
            }
        }

        return count;
    }

    public void Pass()
    {
        int size = _matrix.GetLength(0);
        //int[,] matrix = _matrix;
        int[,] matrix = new int[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (x == 0 || y == 0 || x == size - 1 || y == size - 1)
                {
                    matrix[x, y] = 1;
                    continue;
                }

                int neighbours = CountWallNeighbours(x, y);
                if (neighbours < 4)
                {
                    matrix[x, y] = 0;
                }
                else if (neighbours > 4)
                {
                    matrix[x, y] = 1;
                }
                else
                {
                    matrix[x, y] = _matrix[x, y];
                }
            }
        }

        _matrix = matrix;
    }

    public void GenerateMatrix()
    {
        int size = _matrix.GetLength(0);
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (x == 0 || y == 0 || x == size - 1 || y == size - 1)
                {
                    _matrix[x, y] = 1;
                    continue;
                }

                int rand = _rng.Next(0, 100);
                if (rand < _fillPercentage) _matrix[x, y] = 1;
            }
        }
    }

    public int[,] NumberCaves(out int counter, out List<int> sizes)
    {
        int size = _matrix.GetLength(0);
        int[,] matrix = new int[size, size];

        counter = 0;

        sizes = new List<int>();

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                // If empty and undiscovered
                if (_matrix[x, y] == 0 && matrix[x, y] == 0)
                {
                    counter++;
                    sizes.Add(0);
                    Queue<int2> queue = new Queue<int2>();

                    queue.Enqueue(new(x, y));

                    while (queue.Count > 0)
                    {
                        // Get Current Position
                        int2 position = queue.Peek();
                        sizes[counter - 1] += 1;

                        // Set Position to Counter
                        matrix[position.x, position.y] = counter;


                        int2 checkPosition = new(position.x + 1, position.y);
                        if (_matrix[checkPosition.x, checkPosition.y] == 0 && matrix[checkPosition.x, checkPosition.y] == 0)
                        {
                            queue.Enqueue(checkPosition);
                            matrix[checkPosition.x, checkPosition.y] = -1;
                        }

                        checkPosition = new(position.x - 1, position.y);
                        if (_matrix[checkPosition.x, checkPosition.y] == 0 && matrix[checkPosition.x, checkPosition.y] == 0)
                        {
                            queue.Enqueue(checkPosition);
                            matrix[checkPosition.x, checkPosition.y] = -1;
                        }


                        checkPosition = new(position.x, position.y + 1);
                        if (_matrix[checkPosition.x, checkPosition.y] == 0 && matrix[checkPosition.x, checkPosition.y] == 0)
                        {
                            queue.Enqueue(checkPosition);
                            matrix[checkPosition.x, checkPosition.y] = -1;
                        }

                        checkPosition = new(position.x, position.y - 1);
                        if (_matrix[checkPosition.x, checkPosition.y] == 0 && matrix[checkPosition.x, checkPosition.y] == 0)
                        {
                            queue.Enqueue(checkPosition);
                            matrix[checkPosition.x, checkPosition.y] = -1;
                        }


                        queue.Dequeue();
                    }
                }
            }
        }

        return matrix;
    }

    public int[,] MaskMatrix(int[,] matrix, int desired, bool invert = false, bool set = false)
    {
        for (int x = 0; x < matrix.GetLength(0); x++)
        {
            for (int y = 0; y < matrix.GetLength(1); y++)
            {
                if (matrix[x, y] != desired && !invert)
                {
                    matrix[x, y] = 0;
                }
                else if (matrix[x, y] == desired && invert)
                {
                    matrix[x, y] = 0;
                }

                if (set)
                {
                    if (matrix[x, y] != desired && !invert)
                    {
                        _matrix[x, y] = 1;
                    }
                    else if (matrix[x, y] != desired && invert)
                    {
                        _matrix[x, y] = 1;
                    }
                }
            }
        }

        return matrix;
    }

    public int GetNeighbourValue(int x, int y, int[,] matrix)
    {
        if (matrix[x - 1, y] != 0) return matrix[x - 1, y];

        if (matrix[x, y - 1] != 0) return matrix[x, y - 1];

        if (matrix[x + 1, y] != 0) return matrix[x + 1, y];

        if (matrix[x, y + 1] != 0) return matrix[x, y + 1];

        return 0;
    }


    public byte GetTileCase(int x, int y)
    {
        return (byte)((_matrix[x, y] * 1)
            + (_matrix[x + 1, y] * 2)
            + (_matrix[x + 1, y + 1] * 4)
            + (_matrix[x, y + 1]) * 8);
    }


    public void DirtyTile(int x, int y)
    {
        //_tileMap[x, y] = GetTileCase(x, y);

        for (int oX = -1; oX < 2; oX++)
        {
            for (int oY = -1; oY < 2; oY++)
            {
                _tileMap[x + oX, y + oY] = GetTileCase(x + oX, y + oY);
            }
        }
    }

    public void SetTile(int x, int y, int value)
    {
        _matrix[x, y] = value;
        DirtyTile(x, y);
    }

    public void SwapTile(int x, int y)
    {
        if (_matrix[x, y] == 0) _matrix[x, y] = 1;
        else _matrix[x, y] = 0;
        DirtyTile(x, y);
    }

    public void GenerateTileMap()
    {
        int size = _matrix.GetLength(0);
        for (int x = 0; x < size - 1; x++)
        {
            for (int y = 0; y < size - 1; y++)
            {
                _tileMap[x, y] = GetTileCase(x, y);
            }
        }
    }


    public int[,] GetMatrix()
    {
        return _matrix;
    }

    public void SetMatrix(int[,] m)
    {
        _matrix = m;
    }

    public int GetCell(int x, int y)
    {
        return _matrix[x, y];
    }

    public byte[,] GetTileMap()
    {
        return _tileMap;
    }

}


public class Cave3
{
    // Wall = 1, Empty = 0
    private int[,,] _matrix;
    private readonly float _fillPercentage;
    private readonly System.Random _rng;

    public Cave3(int size, int height, float fillPercentage, int seed)
    {
        _matrix = new int[size, height, size];
        _fillPercentage = fillPercentage;
        _rng = new System.Random(seed);
    }

    // Counts the 26 surrounding cells.
    // Any position outside the matrix is treated as a wall.
    public int CountWallNeighbours(int x, int y, int z)
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        if (x < 0 || x >= xSize ||
            y < 0 || y >= ySize ||
            z < 0 || z >= zSize)
        {
            throw new ArgumentOutOfRangeException(
                "The requested cell is outside the matrix.");
        }

        int count = 0;

        for (int oX = -1; oX <= 1; oX++)
        {
            for (int oY = -1; oY <= 1; oY++)
            {
                for (int oZ = -1; oZ <= 1; oZ++)
                {
                    // Don't count the current cell.
                    if (oX == 0 && oY == 0 && oZ == 0)
                        continue;

                    int neighbourX = x + oX;
                    int neighbourY = y + oY;
                    int neighbourZ = z + oZ;

                    // Treat cells outside the matrix as walls.
                    if (neighbourX < 0 || neighbourX >= xSize ||
                        neighbourY < 0 || neighbourY >= ySize ||
                        neighbourZ < 0 || neighbourZ >= zSize)
                    {
                        count++;
                    }
                    else
                    {
                        count += _matrix[neighbourX, neighbourY, neighbourZ];
                    }
                }
            }
        }

        return count;
    }

    public void Pass()
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        int[,,] matrix = new int[xSize, ySize, zSize];

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int z = 0; z < zSize; z++)
                {
                    // Keep the outer boundary solid.
                    if (x == 0 || y == 0 || z == 0 ||
                        x == xSize - 1 ||
                        y == ySize - 1 ||
                        z == zSize - 1)
                    {
                        matrix[x, y, z] = 1;
                        continue;
                    }

                    int neighbours = CountWallNeighbours(x, y, z);

                    if (neighbours < 9)
                    {
                        matrix[x, y, z] = 0;
                    }
                    else if (neighbours > 14)
                    {
                        matrix[x, y, z] = 1;
                    }
                    else
                    {
                        // Keep the previous cell state.
                        matrix[x, y, z] = _matrix[x, y, z];
                    }
                }
            }
        }

        _matrix = matrix;
    }

    public void GenerateMatrix()
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int z = 0; z < zSize; z++)
                {
                    // Keep the outer boundary solid.
                    if (x == 0 || y == 0 || z == 0 ||
                        x == xSize - 1 ||
                        y == ySize - 1 ||
                        z == zSize - 1)
                    {
                        _matrix[x, y, z] = 1;
                        continue;
                    }

                    // Randomly generate walls and empty cells.
                    _matrix[x, y, z] =
                        _rng.NextDouble() < _fillPercentage ? 1 : 0;
                }
            }
        }
    }

    public int[,,] GetMatrix()
    {
        return _matrix;
    }

    public int GetCell(int x, int y, int z)
    {
        return _matrix[x, y, z];
    }
}

public class Cave3D
{
    // Wall = 1, Empty = 0
    private int[,,] _matrix;
    private int[,,] _matrixCopy;

    private readonly float _fillPercentage;
    private readonly System.Random _rng;

    public Cave3D(int size, int height, float fillPercentage, int seed)
    {

        _matrix = new int[size, height, size];
        _matrixCopy = new int[size, height, size];

        _fillPercentage = fillPercentage;
        _rng = new System.Random(seed);
    }

    // Counts the 26 surrounding cells.
    // Any position outside the matrix is treated as a wall.
    public int CountWallNeighbours(int x, int y, int z)
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        if (x < 0 || x >= xSize ||
            y < 0 || y >= ySize ||
            z < 0 || z >= zSize)
        {
            return 0;
        }

        int count = 0;

        for (int oX = -1; oX <= 1; oX++)
        {
            for (int oY = -1; oY <= 1; oY++)
            {
                for (int oZ = -1; oZ <= 1; oZ++)
                {
                    // Don't count the current cell.
                    if (oX == 0 && oY == 0 && oZ == 0)
                        continue;

                    int neighbourX = x + oX;
                    int neighbourY = y + oY;
                    int neighbourZ = z + oZ;

                    // Treat cells outside the matrix as walls.
                    if (neighbourX < 0 || neighbourX >= xSize ||
                        neighbourY < 0 || neighbourY >= ySize ||
                        neighbourZ < 0 || neighbourZ >= zSize)
                    {
                        count++;
                    }
                    else
                    {
                        count += _matrix[neighbourX, neighbourY, neighbourZ];
                    }
                }
            }
        }

        return count;
    }

    public void Pass()
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int z = 0; z < zSize; z++)
                {
                    // Keep the outer boundary solid.
                    if (x == 0 || y == 0 || z == 0 ||
                        x == xSize - 1 ||
                        y == ySize - 1 ||
                        z == zSize - 1)
                    {
                        _matrixCopy[x, y, z] = 1;
                        continue;
                    }

                    int neighbours = CountWallNeighbours(x, y, z);

                    if (neighbours < 11)
                    {
                        _matrixCopy[x, y, z] = 0;
                    }
                    else if (neighbours > 14)
                    {
                        _matrixCopy[x, y, z] = 1;
                    }
                    else
                    {
                        // Keep the previous cell state.
                        _matrixCopy[x, y, z] = _matrix[x, y, z];
                    }
                }
            }
        }

        // Swap the matrices instead of allocating a new one.
        int[,,] temp = _matrix;
        _matrix = _matrixCopy;
        _matrixCopy = temp;
    }

    public void GenerateMatrix()
    {
        int xSize = _matrix.GetLength(0);
        int ySize = _matrix.GetLength(1);
        int zSize = _matrix.GetLength(2);

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int z = 0; z < zSize; z++)
                {
                    if (x == 0 || y == 0 || z == 0 ||
                        x == xSize - 1 ||
                        y == ySize - 1 ||
                        z == zSize - 1)
                    {
                        _matrix[x, y, z] = 1;
                        continue;
                    }

                    _matrix[x, y, z] = _rng.NextDouble() < _fillPercentage ? 1 : 0;
                }
            }
        }
    }

    public int[,,] GetMatrix()
    {
        return _matrix;
    }

    public int GetCell(int x, int y, int z)
    {
        return _matrix[x, y, z];
    }
}
