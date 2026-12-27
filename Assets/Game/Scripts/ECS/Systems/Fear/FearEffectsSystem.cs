using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class FearEffectsSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _filter;
        private EcsPool<FearFactor> _fearPool;
        private EcsPool<FearEffects> _effectsPool;

        public FearEffectsSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<FearFactor>().Inc<FearEffects>().End();
            _fearPool = world.GetPool<FearFactor>();
            _effectsPool = world.GetPool<FearEffects>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                float fear = Mathf.Clamp01(_fearPool.Get(entity).Value / Mathf.Max(0.0001f, _config.MaxValue));
                ref FearEffects effects = ref _effectsPool.Get(entity);

                effects.LookLag = _config.LookLagMax * FearConfig.EvaluateAbove(fear, _config.LookLagThreshold, _config.LookLagCurve);

                float slow = FearConfig.EvaluateAbove(fear, _config.MoveSlowThreshold, _config.MoveSlowCurve);
                effects.MoveSpeedMultiplier = Mathf.Lerp(1f, _config.MoveSpeedAtMax, slow);

                effects.InteractHoldTime = fear > _config.TremorThreshold
                    ? Mathf.Lerp(_config.TremorHoldMin, _config.TremorHoldMax,
                        FearConfig.EvaluateAbove(fear, _config.TremorThreshold, _config.TremorCurve))
                    : 0f;
            }
        }
    }
}
