using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Final
{
    [Flags]
    public enum Face
    {
        NONE = 0,
        // +Y
        UP = 0b_0000_0001,
        // -Y
        DOWN = 0b_0000_0010,
        // +Z
        NORTH = 0b_0000_0100,
        // -Z
        SOUTH = 0b_0000_1000,
        // +X
        EAST = 0b_0001_0000,
        // -X
        WEST = 0b_0010_0000
    }


    [Serializable]
    public struct TexturesRef
    {
        public int id;
        public Rect all;
        public Rect side;
        public Rect top;
        public Rect bottom;
    }
    public struct TextureReference
    {
        public Rect all;
        public Rect side;
        public Rect top;
        public Rect bottom;

        public TextureReference(Rect all, Rect side, Rect top, Rect bottom)
        {
            this.all = all;

            this.side = side;

            this.top = top;

            this.bottom = bottom;
        }

        public TextureReference(Rect all, Rect side, Rect top, Rect bottom, int textureSize)
        {
            this.all = all;
            this.all.x /= textureSize;
            this.all.y /= textureSize;
            this.all.width /= textureSize;
            this.all.height /= textureSize;

            this.side = side;
            this.side.x /= textureSize;
            this.side.y /= textureSize;
            this.side.width /= textureSize;
            this.side.height /= textureSize;

            this.top = top;
            this.top.x /= textureSize;
            this.top.y /= textureSize;
            this.top.width /= textureSize;
            this.top.height /= textureSize;

            this.bottom = bottom;
            this.bottom.x /= textureSize;
            this.bottom.y /= textureSize;
            this.bottom.width /= textureSize;
            this.bottom.height /= textureSize;
        }

        public Rect GetDefault()
        {
            return all;
        }

        public Rect GetSide()
        {
            if (side.x < 0 || side.y < 0) return all;
            return side;
        }
        public Rect GetTop()
        {
            if (top.x < 0 || top.y < 0) return all;
            return top;
        }
        public Rect GetBottom()
        {
            if (bottom.x < 0|| bottom.y < 0) return all;
            return bottom;
        }
    }

    [CreateAssetMenu(fileName = "Textures", menuName = "Scriptable Objects/Textures")]
    public class Textures : ScriptableObject
    {
        public Texture2D colourAtlas;

        public int textureSize;

        public TexturesRef backupTexture;

        [SerializeField] private TexturesRef[] texturesReference;

        public Dictionary<int, TextureReference> textureReferences = new();

        public TextureReference GetTextureReference(int index)
        {
            if (textureReferences.ContainsKey(index)) return textureReferences[index];
            return new(backupTexture.all, backupTexture.side, backupTexture.top, backupTexture.bottom, textureSize);
        }

        public void GenerateDictionary()
        {
            textureReferences.Clear();

            

            foreach (TexturesRef texturesRef in texturesReference)
            {
                textureReferences.Add(texturesRef.id, new(texturesRef.all, texturesRef.side, texturesRef.top, texturesRef.bottom, textureSize));
            }
        }
    }
}
