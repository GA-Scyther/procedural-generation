using System;
using UnityEngine;


namespace LSystem
{
    [Serializable]
    public struct LSystemRule
    {
        public LSystemCase[] _cases;
    }
    

    [Serializable]
    public struct LSystemCase
    {
        public int _weight;
        public string _replacement;

        LSystemCase(int weight, string replacement)
        {
            _weight = weight;
            _replacement = replacement;
        }

    }
}