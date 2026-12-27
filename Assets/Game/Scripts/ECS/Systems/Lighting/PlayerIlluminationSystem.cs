using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Lighting
{
    public class PlayerIlluminationSystem : IEcsInitSystem, IEcsRunSystem
    {
        private const float DirectionalProbeDistance = 50f;

        private readonly FearConfig _config;
        private readonly RaycastHit[] _hits = new RaycastHit[16];

        private EcsFilter _filter;
        private EcsPool<PlayerRefs> _refsPool;
        private EcsPool<Illumination> _illuminationPool;
        private Light[] _lights = new Light[0];
        private float _refreshTimer;

        public PlayerIlluminationSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<PlayerRefs>().Inc<Illumination>().End();
            _refsPool = world.GetPool<PlayerRefs>();
            _illuminationPool = world.GetPool<Illumination>();
        }

        public void Run(IEcsSystems systems)
        {
            _refreshTimer -= Time.deltaTime;
            if (_refreshTimer <= 0f)
            {
                _refreshTimer = _config.LightCacheRefresh;
                _lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            }

            foreach (int entity in _filter)
            {
                PlayerRefs refs = _refsPool.Get(entity);
                if (refs.HeadTransform == null)
                    continue;

                Transform ignore = refs.CharacterController != null ? refs.CharacterController.transform : null;
                _illuminationPool.Get(entity).Value = Estimate(refs.HeadTransform.position, ignore);
            }
        }

        private float Estimate(Vector3 point, Transform ignore)
        {
            float total = _config.AmbientIllumination;

            foreach (Light light in _lights)
            {
                if (light == null || light.isActiveAndEnabled == false || light.intensity <= 0f)
                    continue;

                if (light.type == LightType.Directional)
                {
                    Vector3 toLight = -light.transform.forward;
                    if (IsBlocked(point, point + toLight * DirectionalProbeDistance, ignore, null) == false)
                        total += light.intensity * _config.DirectionalWeight;
                    continue;
                }

                if (light.type != LightType.Point && light.type != LightType.Spot)
                    continue;

                Vector3 lightPosition = light.transform.position;
                Vector3 offset = point - lightPosition;
                float distance = offset.magnitude;
                if (distance >= light.range)
                    continue;

                float window = 1f - (distance / light.range) * (distance / light.range);
                float contribution = light.intensity * window * window / Mathf.Max(distance * distance, 1f);

                if (light.type == LightType.Spot && distance > 0.001f)
                {
                    float angle = Vector3.Angle(light.transform.forward, offset);
                    float outer = light.spotAngle * 0.5f;
                    float inner = light.innerSpotAngle * 0.5f;
                    contribution *= 1f - Mathf.InverseLerp(inner, Mathf.Max(outer, inner + 0.01f), angle);
                }

                if (contribution <= 0f)
                    continue;

                if (IsBlocked(lightPosition, point, ignore, light.transform))
                    contribution *= _config.OccludedLightFactor;

                total += contribution;
            }

            return total;
        }

        private bool IsBlocked(Vector3 from, Vector3 to, Transform ignore, Transform lightRoot)
        {
            Vector3 direction = to - from;
            float distance = direction.magnitude;
            if (distance < 0.01f)
                return false;

            int count = Physics.RaycastNonAlloc(from, direction / distance, _hits, distance, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Transform other = _hits[i].collider.transform;
                if (ignore != null && other.IsChildOf(ignore))
                    continue;
                if (lightRoot != null && (other.IsChildOf(lightRoot) || lightRoot.IsChildOf(other)))
                    continue;
                return true;
            }

            return false;
        }
    }
}
