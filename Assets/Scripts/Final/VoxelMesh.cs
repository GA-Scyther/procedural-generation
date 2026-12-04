using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

namespace Final
{
    public class VoxelMesh
    {
        public List<Vector3> verticies;
        public List<int> triangles;
        public List<Vector3> normals;
        public List<Vector2> uvs;

        public VoxelMesh()
        {
            verticies = new List<Vector3>();
            triangles = new List<int>();
            normals = new List<Vector3>();
            uvs = new List<Vector2>();
        }

        public Mesh ToMesh(Mesh mesh = null)
        {
            if (mesh == null) mesh = new Mesh();

            mesh.vertices = verticies.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.normals = normals.ToArray();
            mesh.uv = uvs.ToArray();

            return mesh;
        }

        public void Clear()
        {
            verticies.Clear(); 
            triangles.Clear(); 
            normals.Clear();
            uvs.Clear();
        }

        public void SafeGet(byte[] data, int index, byte normal = 0)
        {
        }

        public void AddArray(byte[] data, int size, Textures textures, int padding = 0, bool outOfBoundsWall = true)
        {

            // Stride references
            int xStride = 1;
            int yStride = size;
            int zStride = size * size;

            for (int z = padding; z < size - padding; z++)
            {
                for (int y = padding; y < size - padding; y++)
                {
                    for (int x = padding; x < size - padding; x++)
                    {
                        int index = x + y * yStride + z * zStride;

                        // If not air
                        if (data[index] == 0) continue;
                        else
                        {
                            Face face = Face.NONE;

                            // X
                            if (x + 1 < size ? data[index + xStride] == 0 : outOfBoundsWall) face |= Face.EAST;
                            if (x > 0 ? data[index - xStride] == 0 : outOfBoundsWall) face |= Face.WEST;

                            // Y
                            if (y + 1 < size ? data[index + yStride] == 0 : outOfBoundsWall) face |= Face.UP;
                            if (y > 0 ? data[index - yStride] == 0 : outOfBoundsWall) face |= Face.DOWN;

                            // Z
                            if (z + 1 < size ? data[index + zStride] == 0 : outOfBoundsWall) face |= Face.NORTH;
                            if (z > 0 ? data[index - zStride] == 0 : outOfBoundsWall) face |= Face.SOUTH;

                            if (face != Face.NONE)
                            {
                                AddCube(new(x - padding, y - padding, z - padding), face, textures.GetTextureReference(data[index]));
                            }
                        }
                    }
                }
            }
        }

        public void AddCube(Vector3 pos, Face faces, TextureReference textureReference)
        {
            if ((faces & Face.DOWN) != 0)
            {
                FaceDown(pos, textureReference.GetBottom());
            }
            if ((faces & Face.UP) != 0)
            {
                FaceUp(pos, textureReference.GetTop());
            }
            if ((faces & Face.NORTH) != 0)
            {
                FaceNorth(pos, textureReference.GetSide());
            }
            if ((faces & Face.SOUTH) != 0)
            {
                FaceSouth(pos, textureReference.GetSide());
            }
            if ((faces & Face.EAST) != 0)
            {
                FaceEast(pos, textureReference.GetSide());
            }
            if ((faces & Face.WEST) != 0)
            {
                FaceWest(pos, textureReference.GetSide());
            }
        }

        #region Faces
        private void FaceDown(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos);
            normals.Add(Vector3.down);

            // B (East)
            verticies.Add(pos + Vector3.right);
            normals.Add(Vector3.down);

            // C (North, East)
            verticies.Add(pos + Vector3.forward + Vector3.right);
            normals.Add(Vector3.down);

            // D (North)
            verticies.Add(pos + Vector3.forward);
            normals.Add(Vector3.down);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.x, uv.yMax));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.xMax, uv.y));
        }
        private void FaceUp(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos + Vector3.up);
            normals.Add(Vector3.up);

            // B (East)
            verticies.Add(pos + Vector3.forward + Vector3.up);
            normals.Add(Vector3.up);

            // C (North, East)
            verticies.Add(pos + Vector3.forward + Vector3.right + Vector3.up);
            normals.Add(Vector3.up);

            // D (North)
            verticies.Add(pos + Vector3.right + Vector3.up);
            normals.Add(Vector3.up);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.xMax, uv.y));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.x, uv.yMax));
        }
        private void FaceNorth(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos + Vector3.forward);
            normals.Add(Vector3.forward);

            // B
            verticies.Add(pos + Vector3.forward + Vector3.right);
            normals.Add(Vector3.forward);

            // C
            verticies.Add(pos + Vector3.forward + Vector3.right + Vector3.up);
            normals.Add(Vector3.forward);

            // D
            verticies.Add(pos + Vector3.forward + Vector3.up);
            normals.Add(Vector3.forward);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.xMax, uv.y));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.x, uv.yMax));
        }
        private void FaceSouth(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos);
            normals.Add(Vector3.back);

            // B
            verticies.Add(pos + Vector3.up);
            normals.Add(Vector3.back);

            // C
            verticies.Add(pos + Vector3.right + Vector3.up);
            normals.Add(Vector3.back);

            // D
            verticies.Add(pos + Vector3.right);
            normals.Add(Vector3.back);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.x, uv.yMax));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.xMax, uv.y));
        }
        private void FaceEast(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos + Vector3.right);
            normals.Add(Vector3.right);

            // B
            verticies.Add(pos + Vector3.right + Vector3.up);
            normals.Add(Vector3.right);

            // C
            verticies.Add(pos + Vector3.right + Vector3.up + Vector3.forward);
            normals.Add(Vector3.right);

            // D
            verticies.Add(pos + Vector3.right + Vector3.forward);
            normals.Add(Vector3.right);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.x, uv.yMax));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.xMax, uv.y));
        }
        private void FaceWest(Vector3 pos, Rect uv)
        {
            int vIndex = verticies.Count;

            // A (Start)
            verticies.Add(pos);
            normals.Add(Vector3.left);

            // B
            verticies.Add(pos + Vector3.forward);
            normals.Add(Vector3.left);

            // C
            verticies.Add(pos + Vector3.up + Vector3.forward);
            normals.Add(Vector3.left);

            // D
            verticies.Add(pos + Vector3.up);
            normals.Add(Vector3.left);

            // Triangles
            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 1); // B
            triangles.Add(vIndex + 2); // C

            triangles.Add(vIndex); // A
            triangles.Add(vIndex + 2); // C
            triangles.Add(vIndex + 3); // D

            // UVs
            uvs.Add(new(uv.x, uv.y));
            uvs.Add(new(uv.xMax, uv.y));
            uvs.Add(new(uv.xMax, uv.yMax));
            uvs.Add(new(uv.x, uv.yMax));
        }
        #endregion
    }
}
