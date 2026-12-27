using System.Collections.Generic;
using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Anomalies;
using Game.Scripts.Views;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Lighting
{
    public class AnomalyLightFlickerSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly AtmosphereConfig _config;
        private readonly List<LightFlicker> _flickers = new List<LightFlicker>();

        private EcsFilter _anomalyFilter;
        private EcsPool<Anomaly> _anomalyPool;
        private float _timer;

        public AnomalyLightFlickerSystem(AtmosphereConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _anomalyFilter = world.Filter<Anomaly>().End();
            _anomalyPool = world.GetPool<Anomaly>();

            foreach (LightFlicker flicker in Object.FindObjectsByType<LightFlicker>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (flicker.AnomalyReactive)
                    _flickers.Add(flicker);
            }
        }

        public void Run(IEcsSystems systems)
        {
            if (_flickers.Count == 0 || _config == null)
                return;

            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            _timer = _config.AnomalyFlickerCheckInterval;
            float radiusSqr = _config.AnomalyFlickerRadius * _config.AnomalyFlickerRadius;

            foreach (LightFlicker flicker in _flickers)
            {
                if (flicker == null)
                    continue;

                bool near = IsNearActiveAnomaly(flicker.transform.position, radiusSqr);
                if (flicker.enabled != near)
                    flicker.enabled = near;
            }
        }

        private bool IsNearActiveAnomaly(Vector3 position, float radiusSqr)
        {
            foreach (int entity in _anomalyFilter)
            {
                ref Anomaly anomaly = ref _anomalyPool.Get(entity);
                if (anomaly.Target == null || anomaly.Target.activeInHierarchy == false)
                    continue;

                Vector3 point = anomaly.Renderer != null ? anomaly.Renderer.bounds.center : anomaly.Target.transform.position;
                if ((point - position).sqrMagnitude <= radiusSqr)
                    return true;
            }

            return false;
        }
    }
}
