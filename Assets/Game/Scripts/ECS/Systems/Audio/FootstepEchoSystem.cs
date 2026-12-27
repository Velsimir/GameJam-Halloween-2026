using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Audio;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Components.Walk;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Audio
{
    public class FootstepEchoSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly AudioConfig _config;
        private readonly float _extraChanceScale;

        private EcsWorld _world;
        private EcsFilter _zoneFilter;
        private EcsFilter _stepFilter;
        private EcsFilter _playerFilter;
        private EcsPool<FootstepEchoZone> _poolZone;
        private EcsPool<FootstepEvent> _poolStep;
        private EcsPool<FootstepEchoState> _poolState;
        private EcsPool<FootstepEchoPending> _poolPending;

        public FootstepEchoSystem(AudioConfig config, float extraChanceScale = 1f)
        {
            _extraChanceScale = Mathf.Max(0f, extraChanceScale);
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _zoneFilter = _world.Filter<FootstepEchoZone>().End();
            _stepFilter = _world.Filter<FootstepEvent>().End();
            _playerFilter = _world.Filter<PlayerTag>().End();
            _poolZone = _world.GetPool<FootstepEchoZone>();
            _poolStep = _world.GetPool<FootstepEvent>();
            _poolState = _world.GetPool<FootstepEchoState>();
            _poolPending = _world.GetPool<FootstepEchoPending>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                if (_poolState.Has(player) == false)
                    _poolState.Add(player);

                ref FootstepEchoState state = ref _poolState.Get(player);
                bool inside = IsInside();
                bool stepped = false;

                foreach (int step in _stepFilter)
                {
                    stepped = true;
                    state.SinceStep = 0f;
                    state.Left = _poolStep.Get(step).Left;
                    state.Armed = inside;

                    if (inside)
                        Schedule(Random.Range(_config.EchoDelayMin, _config.EchoDelayMax), state.Left);
                }

                if (stepped)
                    return;

                state.SinceStep += Time.deltaTime;
                if (state.Armed == false || state.SinceStep < _config.EchoStopGap)
                    return;

                state.Armed = false;
                if (inside && Random.value < Mathf.Clamp01(_config.EchoExtraChance * _extraChanceScale))
                    Schedule(Random.Range(_config.EchoExtraDelayMin, _config.EchoExtraDelayMax), !state.Left);

                return;
            }
        }

        private bool IsInside()
        {
            foreach (int zone in _zoneFilter)
            {
                if (_poolZone.Get(zone).Inside)
                    return true;
            }

            return false;
        }

        private void Schedule(float delay, bool left)
        {
            ref FootstepEchoPending pending = ref _poolPending.Add(_world.NewEntity());
            pending.Delay = delay;
            pending.Left = left;
        }
    }
}
