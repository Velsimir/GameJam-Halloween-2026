using Game.Scripts.ECS.Components.Doors;
using Game.Scripts.ECS.Components.Scenario;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Doors
{
    public class DoorLockPointAvailabilitySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<DoorLockPoint> _poolLockPoint;
        private EcsPool<ScenarioActive> _poolActive;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<DoorLockPoint>().End();
            _poolLockPoint = world.GetPool<DoorLockPoint>();
            _poolActive = world.GetPool<ScenarioActive>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref var lockPoint = ref _poolLockPoint.Get(entity);
                bool available = _poolActive.Has(entity);

                if (lockPoint.Collider != null && lockPoint.Collider.enabled != available)
                    lockPoint.Collider.enabled = available;
            }
        }
    }
}
