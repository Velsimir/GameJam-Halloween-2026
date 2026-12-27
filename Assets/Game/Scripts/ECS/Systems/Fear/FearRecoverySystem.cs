using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.DayObjects;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class FearRecoverySystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _playerFilter;
        private EcsFilter _safeZoneFilter;
        private EcsPool<FearZoneContact> _contactPool;
        private EcsPool<Illumination> _illuminationPool;
        private EcsPool<LyingInBed> _lyingPool;
        private EcsPool<SafeZone> _safeZonePool;
        private EcsPool<PlayerRefs> _refsPool;

        public FearRecoverySystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _playerFilter = world.Filter<PlayerTag>().Inc<FearZoneContact>().Inc<PlayerRefs>().End();
            _safeZoneFilter = world.Filter<SafeZone>().End();
            _contactPool = world.GetPool<FearZoneContact>();
            _illuminationPool = world.GetPool<Illumination>();
            _lyingPool = world.GetPool<LyingInBed>();
            _safeZonePool = world.GetPool<SafeZone>();
            _refsPool = world.GetPool<PlayerRefs>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                float multiplier = 1f;
                PlayerRefs refs = _refsPool.Get(player);

                if (refs.CharacterController != null)
                {
                    Vector3 position = refs.CharacterController.bounds.center;
                    foreach (int zone in _safeZoneFilter)
                    {
                        ref SafeZone safeZone = ref _safeZonePool.Get(zone);
                        if (safeZone.Area.Contains(position))
                            multiplier = Mathf.Max(multiplier, safeZone.DecayMultiplier);
                    }
                }

                if (_illuminationPool.Has(player) && _illuminationPool.Get(player).Value >= _config.LitThreshold)
                    multiplier = Mathf.Max(multiplier, _config.LitDecayMultiplier);

                if (_lyingPool.Has(player))
                    multiplier = Mathf.Max(multiplier, _config.BedDecayMultiplier);

                _contactPool.Get(player).DecayMultiplier = multiplier;
            }
        }
    }
}
