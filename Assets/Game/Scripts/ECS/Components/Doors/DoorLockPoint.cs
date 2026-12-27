using Game.Scripts.Configs;
using Game.Scripts.ECS.Authoring;
using UnityEngine;

namespace Game.Scripts.ECS.Components.Doors
{
    public struct DoorLockPoint
    {
        public InteractionObjectAuthoring Door;
        public Collider Collider;
        public ItemDefinition Item;
        public string StepId;
        public string DoorLockedPromptKey;
        public string LockedThoughtKey;
        public string UnlockedThoughtKey;
        public string LockDoneThoughtKey;
        public string NoItemThoughtKey;
    }
}
