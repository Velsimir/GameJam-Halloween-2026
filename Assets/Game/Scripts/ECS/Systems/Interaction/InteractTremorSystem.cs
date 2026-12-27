using Game.Scripts.ECS.Components.DayObjects;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Peepholes;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Components.Scenario;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Interaction
{
    public class InteractTremorSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsWorld _world;
        private EcsFilter _playerFilter;
        private EcsFilter _requestFilter;
        private EcsPool<InteractInput> _inputPool;
        private EcsPool<FearEffects> _effectsPool;
        private EcsPool<InteractTremor> _tremorPool;
        private EcsPool<InteractionRequest> _requestPool;
        private EcsPool<Focused> _focusedPool;

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _playerFilter = _world.Filter<PlayerTag>().Inc<InteractInput>().Inc<FearEffects>().End();
            _requestFilter = _world.Filter<InteractionRequest>().Inc<Interactable>()
                .Exc<Peephole>().Exc<BedWake>().Exc<ScenarioLocked>().End();
            _inputPool = _world.GetPool<InteractInput>();
            _effectsPool = _world.GetPool<FearEffects>();
            _tremorPool = _world.GetPool<InteractTremor>();
            _requestPool = _world.GetPool<InteractionRequest>();
            _focusedPool = _world.GetPool<Focused>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                float required = _effectsPool.Get(player).InteractHoldTime;

                if (required > 0f)
                {
                    foreach (int target in _requestFilter)
                    {
                        _requestPool.Del(target);
                        if (_tremorPool.Has(player) == false)
                            _tremorPool.Add(player);

                        ref InteractTremor started = ref _tremorPool.Get(player);
                        started.Target = _world.PackEntity(target);
                        started.Elapsed = 0f;
                        started.Required = required;
                    }
                }

                if (_tremorPool.Has(player) == false)
                    continue;

                ref InteractTremor tremor = ref _tremorPool.Get(player);
                if (_inputPool.Get(player).IsInteractHeld == false
                    || tremor.Target.Unpack(_world, out int holdTarget) == false
                    || _focusedPool.Has(holdTarget) == false)
                {
                    _tremorPool.Del(player);
                    continue;
                }

                tremor.Elapsed += Time.deltaTime;
                if (tremor.Elapsed < tremor.Required)
                    continue;

                if (_requestPool.Has(holdTarget) == false)
                    _requestPool.Add(holdTarget);
                _tremorPool.Del(player);
            }
        }
    }
}
