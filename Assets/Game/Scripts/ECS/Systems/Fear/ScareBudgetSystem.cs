using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class ScareBudgetSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsWorld _world;
        private EcsFilter _requestFilter;
        private EcsFilter _playerFilter;
        private EcsPool<ScareRequest> _poolRequest;
        private EcsPool<ScareSuppressed> _poolSuppressed;
        private EcsPool<ScareBudget> _poolBudget;
        private EcsPool<FalseAlarmRequest> _poolFalseAlarm;

        public ScareBudgetSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _requestFilter = _world.Filter<ScareRequest>().Exc<ScareSuppressed>().End();
            _playerFilter = _world.Filter<PlayerTag>().End();
            _poolRequest = _world.GetPool<ScareRequest>();
            _poolSuppressed = _world.GetPool<ScareSuppressed>();
            _poolBudget = _world.GetPool<ScareBudget>();
            _poolFalseAlarm = _world.GetPool<FalseAlarmRequest>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                if (_poolBudget.Has(player) == false)
                    _poolBudget.Add(player);

                ref ScareBudget budget = ref _poolBudget.Get(player);
                budget.Cooldown = Mathf.Max(0f, budget.Cooldown - Time.deltaTime);
                bool accepted = false;

                foreach (int request in _requestFilter)
                {
                    ScareRequest data = _poolRequest.Get(request);
                    if (data.IgnoreBudget)
                        continue;

                    if (accepted == false && budget.Cooldown <= 0f)
                    {
                        accepted = true;
                        budget.Cooldown = _config.ScareCooldown;
                        continue;
                    }

                    _poolSuppressed.Add(request);

                    if (accepted == false && _config.CooldownMode == ScareCooldownMode.FalseAlarm)
                        _poolFalseAlarm.Add(_world.NewEntity()).Strength = data.Strength;
                }

                return;
            }
        }
    }
}
