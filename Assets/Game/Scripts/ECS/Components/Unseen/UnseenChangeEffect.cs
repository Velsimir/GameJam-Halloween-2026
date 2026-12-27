using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Authoring;
using UnityEngine;

namespace Game.Scripts.ECS.Components.Unseen
{
    public struct UnseenChangeEffect
    {
        public GameObject ToggleObject;
        public bool ToggleActive;
        public Transform MoveObject;
        public Vector3 FromPosition;
        public Quaternion FromRotation;
        public Vector3 ToPosition;
        public Quaternion ToRotation;
        public Light Light;
        public bool LightOn;
        public DoorAuthoring Door;
        public float DoorAngle;
        public SoundDefinition Sound;
        public bool Alternate;
        public bool Changed;
    }
}
