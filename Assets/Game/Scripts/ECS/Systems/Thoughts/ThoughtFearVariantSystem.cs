using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Components.Thoughts;
using Game.Scripts.ECS.Extensions;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Thoughts
{
    public class ThoughtFearVariantSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _requestFilter;
        private EcsFilter _playerFilter;
        private EcsPool<ThoughtRequest> _requestPool;
        private EcsPool<FearFactor> _fearPool;

        public ThoughtFearVariantSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _requestFilter = world.Filter<ThoughtRequest>().End();
            _playerFilter = world.Filter<PlayerTag>().Inc<FearFactor>().End();
            _requestPool = world.GetPool<ThoughtRequest>();
            _fearPool = world.GetPool<FearFactor>();
        }

        public void Run(IEcsSystems systems)
        {
            if (_requestFilter.GetEntitiesCount() == 0 || string.IsNullOrEmpty(_config.FearThoughtSuffix))
                return;

            if (IsAfraid() == false)
                return;

            foreach (int entity in _requestFilter)
            {
                ref ThoughtRequest request = ref _requestPool.Get(entity);
                if (ThoughtDialogueFactory.TryGetKey(request.Asset, out string key) == false)
                    continue;

                if (key.EndsWith(_config.FearThoughtSuffix))
                    continue;

                string fearKey = key + _config.FearThoughtSuffix;
                if (ThoughtDialogueFactory.HasKey(fearKey))
                    request.Asset = ThoughtDialogueFactory.Get(fearKey);
            }
        }

        private bool IsAfraid()
        {
            foreach (int player in _playerFilter)
            {
                float fear = _fearPool.Get(player).Value / UnityEngine.Mathf.Max(0.0001f, _config.MaxValue);
                return fear >= _config.FearThoughtThreshold;
            }

            return false;
        }
    }
}
