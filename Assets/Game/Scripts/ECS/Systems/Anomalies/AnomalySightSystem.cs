using Game.Scripts.ECS.Components.Anomalies;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Extensions;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Anomalies
{
    public class AnomalySightSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly RaycastHit[] _hits = new RaycastHit[16];

        private EcsWorld _world;
        private EcsFilter _anomalyFilter;
        private EcsFilter _playerFilter;
        private EcsPool<Anomaly> _poolAnomaly;
        private EcsPool<PlayerRefs> _poolRefs;
        private EcsPool<InputBlocked> _poolBlocked;

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _anomalyFilter = _world.Filter<Anomaly>().End();
            _playerFilter = _world.Filter<PlayerTag>().Inc<PlayerRefs>().End();
            _poolAnomaly = _world.GetPool<Anomaly>();
            _poolRefs = _world.GetPool<PlayerRefs>();
            _poolBlocked = _world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                if (_poolBlocked.Has(player))
                    continue;

                PlayerRefs refs = _poolRefs.Get(player);
                Transform ignore = refs.CharacterController != null ? refs.CharacterController.transform : null;

                foreach (int entity in _anomalyFilter)
                {
                    ref var anomaly = ref _poolAnomaly.Get(entity);

                    if (anomaly.Seen || anomaly.Target == null || anomaly.Target.activeInHierarchy == false)
                        continue;

                    if (LineOfSight.CanSee(refs.HeadTransform, anomaly.Target.transform, anomaly.Renderer,
                            anomaly.MaxDistance, anomaly.ViewAngle, ignore, _hits) == false)
                        continue;

                    anomaly.Seen = true;
                    _world.RequestThought(anomaly.ThoughtKey);
                }
            }
        }
    }
}
