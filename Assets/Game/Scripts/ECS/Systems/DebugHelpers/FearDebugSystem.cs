#if UNITY_EDITOR
using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.ECS.Systems.DebugHelpers
{
    public class FearDebugSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _filter;
        private EcsPool<FearFactor> _fearPool;
        private EcsPool<FearZoneContact> _contactPool;
        private EcsPool<Illumination> _illuminationPool;
        private EcsPool<AnomalyGaze> _gazePool;
        private EcsPool<ExposedBack> _exposedPool;
        private EcsPool<FearEffects> _effectsPool;

        public FearDebugSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<FearFactor>().End();
            _fearPool = world.GetPool<FearFactor>();
            _contactPool = world.GetPool<FearZoneContact>();
            _illuminationPool = world.GetPool<Illumination>();
            _gazePool = world.GetPool<AnomalyGaze>();
            _exposedPool = world.GetPool<ExposedBack>();
            _effectsPool = world.GetPool<FearEffects>();
        }

        public void Run(IEcsSystems systems)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool raise = keyboard.f9Key.wasPressedThisFrame;
            bool report = keyboard.f10Key.wasPressedThisFrame;
            if (raise == false && report == false) return;

            foreach (int player in _filter)
            {
                ref FearFactor fear = ref _fearPool.Get(player);
                if (raise)
                    fear.Value = _config.MaxValue;

                if (report)
                    Debug.Log($"[Fear] value={fear.Value:0.00} target={(_contactPool.Has(player) ? _contactPool.Get(player).Target : 0f):0.00} " +
                              $"decayX={(_contactPool.Has(player) ? _contactPool.Get(player).DecayMultiplier : 1f):0.0} " +
                              $"light={(_illuminationPool.Has(player) ? _illuminationPool.Get(player).Value : -1f):0.000} " +
                              $"gaze={(_gazePool.Has(player) ? _gazePool.Get(player).Seconds : 0f):0.0}s " +
                              $"back={(_exposedPool.Has(player) ? _exposedPool.Get(player).Seconds : 0f):0.0}s " +
                              $"lag={(_effectsPool.Has(player) ? _effectsPool.Get(player).LookLag : 0f):0.000} " +
                              $"speedX={(_effectsPool.Has(player) ? _effectsPool.Get(player).MoveSpeedMultiplier : 1f):0.00} " +
                              $"hold={(_effectsPool.Has(player) ? _effectsPool.Get(player).InteractHoldTime : 0f):0.00}s");
            }
        }
    }
}
#endif
