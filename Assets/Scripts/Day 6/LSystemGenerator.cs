using LSystem;
using System;
using System.Collections.Generic;
using Unity.Android.Gradle;
using Unity.VisualScripting;
using UnityEngine;

public class LSystemGenerator : MonoBehaviour
{
    public int _seed;

    [Serializable]
    public struct DictRule
    {
        public char _char;
        public LSystemRule _rule;
    }

    public string _axiom;
    public float _branchWidth;
    public float _leafWidth;
    public float _branchLength = 1;

    [Range(0, 10)] public int _passes;
    public GameObject _branchPrefab;
    public GameObject _leafPrefab;
    public Transform _treeStartTransform;
    public MeshFilter _targetMeshFilter;
    public DictRule[] _sRules;

    public bool _preview;

    private LSystemBase _lSystem;
    private TreeTurtle _lturtle;
    private Dictionary<char, LSystemRule> _rules = new Dictionary<char, LSystemRule>();

    private void OnValidate()
    {
        if (_preview && !Application.isPlaying)
        {
            Generate();
        }
    }

    private void Start()
    {
        GenerateTreeMesh();
    }

    public void Generate()
    {
        GenerateDictionary();
        _lSystem = new LSystemBase(_seed, _rules, _axiom);
        _lturtle = new TreeTurtle(Vector3.zero, Quaternion.identity)
        {
            _distance = _branchLength
        };

        for (int i = 0; i < _passes; i++)
        {
            _lSystem.Pass();
        }

        _lturtle.Generate(_lSystem.GetString());
    }

    [ContextMenu("Generate")]
    public void GenerateTreeMesh()
    {
        Generate();

        LSystemLine[] trunks = _lturtle.GetLines();
        Vector3[] leaves = _lturtle.GetLeaves();

        foreach (LSystemLine line in trunks)
        {
            CreateBranch(line);
        }
        foreach (Vector3 leaf in leaves)
        {
            CreateLeaf(leaf);
        }

        _targetMeshFilter.sharedMesh = new Mesh();
        TreeCombiner.Combine(_treeStartTransform, _targetMeshFilter);

        CleanUp();
    }

    public void CreateBranch(LSystemLine line)
    {
        Vector3 direction = line._end - line._start;
        Transform t = Instantiate(_branchPrefab, _treeStartTransform).transform;

        t.localPosition = (line._start + line._end) / 2f;
        t.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
        t.localScale = new Vector3(_branchWidth, direction.magnitude / 2, _branchWidth);
    }
    public void CreateLeaf(Vector3 position)
    {
        Transform t = Instantiate(_leafPrefab, _treeStartTransform).transform;

        t.localPosition = position;
        t.localScale = new Vector3(_leafWidth, _leafWidth, _leafWidth);
        
    }

    public void CleanUp()
    {
        for (int i = _treeStartTransform.childCount - 1; i > -1; i--)
        {
            GameObject child = _treeStartTransform.GetChild(i).gameObject;
            child.SetActive(false);
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
    }

    private void OnDrawGizmos()
    {
        if (_preview && !Application.isPlaying)
        {
            LSystemLine[] trunks = _lturtle.GetLines();
            Vector3[] leaves = _lturtle.GetLeaves();

            foreach (LSystemLine line in trunks)
            {
                Gizmos.DrawLine(line._start, line._end);
            }
            foreach (Vector3 leaf in leaves)
            {
                Gizmos.DrawSphere(leaf, _leafWidth);
            }
        }
    }

    public void GenerateDictionary()
    {
        foreach (DictRule rule in _sRules)
        {
            _rules[rule._char] = rule._rule;
        }
    }
}
