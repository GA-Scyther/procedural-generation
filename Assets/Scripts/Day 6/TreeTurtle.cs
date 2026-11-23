using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LSystem
{
    public class TreeTurtle : LSystemTurtleBase
    {
        private List<Vector3> _leaves;

        public TreeTurtle(Vector3 startPosition, Quaternion startRotation) : base(startPosition, startRotation)
        {
        }

        public override void SetupActions()
        {
            base.SetupActions();

            _actions.Add('X', CreateLeaf);
            _actions.Add('/', Turtle3DTurn);

        }

        public override void Init()
        {
            base.Init();
            _leaves = new List<Vector3>();
        }

        private void CreateLeaf()
        {
            _leaves.Add(_position);
        }

        public Vector3[] GetLeaves()
        {
            return _leaves.ToArray();
        }


        protected override void TurtleLeft()
        {
            _rotation = _rotation * Quaternion.Euler(0, 0, -30);
        }
        protected override void TurtleRight()
        {
            _rotation = _rotation * Quaternion.Euler(0, 0, 30);
        }
        protected virtual void Turtle3DTurn()
        {
            _rotation = _rotation * Quaternion.Euler(0, 120, 0);
        }
    }
}
