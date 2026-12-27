using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class FearSourceSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _filter;
        private EcsPool<FearZoneContact> _contactPool;
        private EcsPool<Illumination> _illuminationPool;
        private EcsPool<AnomalyGaze> _gazePool;
        private EcsPool<ExposedBack> _exposedPool;

        public FearSourceSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<FearZoneContact>().End();
            _contactPool = world.GetPool<FearZoneContact>();
            _illuminationPool = world.GetPool<Illumination>();
            _gazePool = world.GetPool<AnomalyGaze>();
            _exposedPool = world.GetPool<ExposedBack>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                float add = 0f;

                if (_illuminationPool.Has(entity))
                {
                    float light = _illuminationPool.Get(entity).Value;
                    add += _config.DarknessWeight * (1f - Mathf.InverseLerp(_config.DarkFull, _config.DarkThreshold, light));
                }

                if (_gazePool.Has(entity))
                    add += _config.AnomalyGazeWeight * Mathf.Clamp01(_gazePool.Get(entity).Seconds / _config.AnomalyGazeRamp);

                if (_exposedPool.Has(entity))
                {
                    float over = _exposedPool.Get(entity).Seconds - _config.ExposedBackDelay;
                    if (over > 0f)
                        add += _config.ExposedBackWeight * Mathf.Clamp01(over / _config.ExposedBackRamp);
                }

                _contactPool.Get(entity).Target += add;
            }
        }
    }
}
