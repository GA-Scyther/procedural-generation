using System.Collections.Generic;
using System.Linq;
using Unity.Android.Gradle.Manifest;
using Unity.VisualScripting;
using UnityEngine;

namespace LSystem
{

    public struct LSystemLine
    {
        public Vector3 _start;
        public Vector3 _end;

        public LSystemLine(Vector3 start, Vector3 end)
        {
            _start = start;
            _end = end;
        }
    }

    public class LSystemTurtleBase
    {
        public delegate void TurtleAction();

        protected struct TransformSaved
        {
            public Vector3 _position;
            public Quaternion _rotation;

            public TransformSaved(Vector3 position, Quaternion rotation)
            {
                _position = position;
                _rotation = rotation;
            }
        }

        //public LSystemTurtleBase(Vector3 startPosition, Quaternion startRotation)
        //{
        //    _position = startPosition;
        //    _rotation = startRotation;

        //    _transformStack = new Stack<TransformSaved>();
        //}
        public LSystemTurtleBase(Vector3 startPosition, Quaternion startRotation)
        {
            _position = startPosition;
            _rotation = startRotation;

            SetupActions();
        }

        public float _distance = 1;

        public Dictionary<char, TurtleAction> _actions = new Dictionary<char, TurtleAction>();

        protected List<LSystemLine> _lines;
        protected Vector3 _position;
        protected Quaternion _rotation;
        protected Stack<TransformSaved> _transformStack;

        public virtual void SetupActions()
        {
            _actions.Add('F', TurtleForward);
            _actions.Add('-', TurtleLeft);
            _actions.Add('+', TurtleRight);
        }


        public virtual void Init()
        {
            _transformStack = new Stack<TransformSaved>();

            
            _lines = new List<LSystemLine>();
        }

        public void Generate(string _string)
        {
            Init();

            foreach (char c in _string)
            {
                switch (c)
                {
                    //case 'F':
                    //    TurtleForward();
                    //    break;
                    //case '-':
                    //    TurtleLeft();
                    //    break;
                    //case '+':
                    //    TurtleRight();
                    //    break;


                    // Stack Actions
                    case '[':
                        SetTransform();
                        break;
                    case ']':
                        GetTransform();
                        break;
                    // Dictionary Actions
                    default:
                        if (_actions.ContainsKey(c))
                        {
                            _actions[c].Invoke();
                        }
                        break;
                }
            }
        }

        //private void SetTransform(TransformSaved data)
        //{
        //    _transformStack.Push(data);
        //}

        //private TransformSaved GetTransform()
        //{
        //    return _transformStack.Pop();
        //}



        public virtual LSystemLine[] GetLines()
        {
            return _lines.ToArray() ?? null;
        }

        // Actions


        protected virtual void SetTransform()
        {
            TransformSaved data = new(_position, _rotation);
            _transformStack.Push(data);
        }

        protected virtual void GetTransform()
        {
            TransformSaved data = _transformStack.Pop();
            _position = data._position;
            _rotation = data._rotation;
        }

        protected virtual void TurtleForward()
        {
            Vector3 newPosition = _position + (_rotation * Vector3.up) * _distance;

            _lines.Add(new(_position, newPosition));

            _position = newPosition;
        }

        protected virtual void TurtleLeft()
        {
            _rotation = _rotation * Quaternion.Euler(0, 0, -90);
        }

        protected virtual void TurtleRight()
        {
            _rotation = _rotation * Quaternion.Euler(0, 0, 90);
        }
    }
}

