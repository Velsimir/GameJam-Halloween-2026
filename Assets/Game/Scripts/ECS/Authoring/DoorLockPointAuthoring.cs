using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Doors;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Authoring
{
    [RequireComponent(typeof(Collider))]
    public class DoorLockPointAuthoring : InteractionObjectAuthoring
    {
        [SerializeField] private InteractionObjectAuthoring _door;
        [SerializeField] private ItemDefinition _lockItem;
        [SerializeField] private string _completeStepId;
        [SerializeField] private string _doorLockedPromptKey = "ui.door.locked";
        [SerializeField] private string _lockedThoughtKey = "ui.thought.door_locked";
        [SerializeField] private string _unlockedThoughtKey = "ui.thought.door_unlocked";
        [SerializeField] private string _lockDoneThoughtKey = "ui.thought.door_lock_done";
        [SerializeField] private string _noItemThoughtKey = "ui.thought.door_lock_no_keys";

        protected override string DefaultPromptKey => "ui.interact.lock_door";

        protected override void AddSpecificTag(EcsWorld world, int entity)
        {
            ref var lockPoint = ref world.GetPool<DoorLockPoint>().Add(entity);
            lockPoint.Door = _door;
            lockPoint.Collider = GetComponent<Collider>();
            lockPoint.Item = _lockItem;
            lockPoint.StepId = _completeStepId;
            lockPoint.DoorLockedPromptKey = _doorLockedPromptKey;
            lockPoint.LockedThoughtKey = _lockedThoughtKey;
            lockPoint.UnlockedThoughtKey = _unlockedThoughtKey;
            lockPoint.LockDoneThoughtKey = _lockDoneThoughtKey;
            lockPoint.NoItemThoughtKey = _noItemThoughtKey;
            lockPoint.Collider.enabled = false;
        }
    }
}
