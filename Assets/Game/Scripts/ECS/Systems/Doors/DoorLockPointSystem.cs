using Game.Scripts.ECS.Components.Doors;
using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Scenario;
using Game.Scripts.ECS.Extensions;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Doors
{
    public class DoorLockPointSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsWorld _world;
        private EcsFilter _filter;
        private EcsPool<DoorLockPoint> _poolLockPoint;
        private EcsPool<ScenarioActive> _poolActive;
        private EcsPool<Locked> _poolLocked;
        private EcsPool<InteractionPrompt> _poolPrompt;

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _filter = _world.Filter<DoorLockPoint>().Inc<InteractionRequest>().End();
            _poolLockPoint = _world.GetPool<DoorLockPoint>();
            _poolActive = _world.GetPool<ScenarioActive>();
            _poolLocked = _world.GetPool<Locked>();
            _poolPrompt = _world.GetPool<InteractionPrompt>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                if (_poolActive.Has(entity) == false)
                    continue;

                ref var lockPoint = ref _poolLockPoint.Get(entity);

                if (_world.HasItem(lockPoint.Item) == false)
                {
                    _world.RequestThought(lockPoint.NoItemThoughtKey);
                    continue;
                }

                if (lockPoint.Door != null && lockPoint.Door.Entity.Unpack(_world, out int door))
                    LockDoor(door, lockPoint);

                _world.RequestThought(lockPoint.LockDoneThoughtKey);
                _world.CompleteScenarioStep(lockPoint.StepId);
            }
        }

        private void LockDoor(int door, in DoorLockPoint lockPoint)
        {
            ref var locked = ref _poolLocked.Has(door) ? ref _poolLocked.Get(door) : ref _poolLocked.Add(door);
            locked.Item = lockPoint.Item;
            locked.LockedThoughtKey = lockPoint.LockedThoughtKey;
            locked.UnlockedThoughtKey = lockPoint.UnlockedThoughtKey;

            if (_poolPrompt.Has(door))
                _poolPrompt.Get(door).Key = lockPoint.DoorLockedPromptKey;
        }
    }
}
