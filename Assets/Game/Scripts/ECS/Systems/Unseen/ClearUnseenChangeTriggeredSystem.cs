using Game.Scripts.ECS.Components.Unseen;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Unseen
{
    public class ClearUnseenChangeTriggeredSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<UnseenChangeTriggered> _pool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<UnseenChangeTriggered>().End();
            _pool = world.GetPool<UnseenChangeTriggered>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
                _pool.Del(entity);
        }
    }
}
