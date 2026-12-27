using Game.Scripts.ECS.Components.Fear;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class ClearScarePhaseChangedSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<ScarePhaseChanged> _pool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<ScarePhaseChanged>().End();
            _pool = world.GetPool<ScarePhaseChanged>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
                _pool.Del(entity);
        }
    }
}
