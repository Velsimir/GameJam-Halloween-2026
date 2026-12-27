using UnityEngine;

namespace Game.Scripts.ECS.Components.Unseen
{
    public struct UnseenChange
    {
        public Transform Target;
        public Renderer Renderer;
        public float MaxDistance;
        public float ViewAngle;
        public float UnseenSeconds;
        public bool Repeat;
        public bool RequireSeenFirst;
        public string ActiveTargetId;
        public float UnseenTime;
        public bool SeenSinceApply;
        public bool Applied;
    }
}
