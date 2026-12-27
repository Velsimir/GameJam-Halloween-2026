using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Anomalies;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Extensions;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class AnomalyGazeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;
        private readonly RaycastHit[] _hits = new RaycastHit[16];

        private EcsFilter _playerFilter;
        private EcsFilter _anomalyFilter;
        private EcsPool<PlayerRefs> _refsPool;
        private EcsPool<AnomalyGaze> _gazePool;
        private EcsPool<Anomaly> _anomalyPool;
        private EcsPool<InputBlocked> _blockedPool;

        public AnomalyGazeSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _playerFilter = world.Filter<PlayerTag>().Inc<PlayerRefs>().Inc<AnomalyGaze>().End();
            _anomalyFilter = world.Filter<Anomaly>().End();
            _refsPool = world.GetPool<PlayerRefs>();
            _gazePool = world.GetPool<AnomalyGaze>();
            _anomalyPool = world.GetPool<Anomaly>();
            _blockedPool = world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                ref AnomalyGaze gaze = ref _gazePool.Get(player);
                PlayerRefs refs = _refsPool.Get(player);
                bool seeing = _blockedPool.Has(player) == false && SeesAnomaly(refs);

                gaze.Seconds = seeing
                    ? Mathf.Min(gaze.Seconds + Time.deltaTime, _config.AnomalyGazeRamp)
                    : Mathf.Max(0f, gaze.Seconds - _config.AnomalyGazeDecay * Time.deltaTime);
            }
        }

        private bool SeesAnomaly(PlayerRefs refs)
        {
            if (refs.HeadTransform == null)
                return false;

            Transform ignore = refs.CharacterController != null ? refs.CharacterController.transform : null;

            foreach (int entity in _anomalyFilter)
            {
                ref Anomaly anomaly = ref _anomalyPool.Get(entity);
                if (anomaly.Target == null || anomaly.Target.activeInHierarchy == false)
                    continue;

                if (LineOfSight.CanSee(refs.HeadTransform, anomaly.Target.transform, anomaly.Renderer,
                        anomaly.MaxDistance, _config.AnomalyGazeAngle, ignore, _hits))
                    return true;
            }

            return false;
        }
    }
}
