using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    [System.Serializable]
    public struct PuzzleSource
    {
        public Vector3 home;
        public float scale;
        public string name;
        public bool fixedMass;
        public bool centreOnly;
        public bool pushes;
    }
}
