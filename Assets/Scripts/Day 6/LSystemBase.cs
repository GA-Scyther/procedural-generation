using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace LSystem
{
    public class LSystemBase
    {
        // Dictionary for quicker lookup
        //public LSystemRule[] _rules;
        public Dictionary<char, LSystemRule> _rules;
        public int _seed = 0;

        //public string _axiom;


        private System.Random _rng;
        private StringBuilder _string;


        public LSystemBase(int seed, Dictionary<char, LSystemRule> rules, string axiom)
        {
            _seed = seed;
            _rules = rules;
            //_axiom = axiom;

            _string = new StringBuilder(axiom);

            Init();
        }

        public void Init()
        {
            _rng = new System.Random(_seed);
        }


        public void Pass()
        {
            StringBuilder output = new StringBuilder();

            foreach (char c in _string.ToString())
            {
                output.Append(CheckRule(c));
            }

            _string = output;
        }

        public string CheckRule(char c)
        {
            //foreach (LSystemCase i in _rules[c]._cases)
            //{
                
            //}



            if (!_rules.ContainsKey(c))
            {
                return c.ToString();
            }

            int i = _rng.Next(0, _rules[c]._cases.Length);
            return _rules[c]._cases[i]._replacement ?? " ";
        }

        public string GetString()
        {
            return _string.ToString();
        }

    }
}
