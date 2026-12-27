using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.DayObjects;
using Game.Scripts.ECS.Components.Doors;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class ExposedBackSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsFilter _playerFilter;
        private EcsFilter _openingFilter;
        private EcsFilter _doorFilter;
        private EcsPool<PlayerRefs> _refsPool;
        private EcsPool<Illumination> _illuminationPool;
        private EcsPool<ExposedBack> _exposedPool;
        private EcsPool<FearOpening> _openingPool;
        private EcsPool<Door> _doorPool;
        private EcsPool<InputBlocked> _blockedPool;

        public ExposedBackSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _playerFilter = world.Filter<PlayerTag>().Inc<PlayerRefs>().Inc<Illumination>().Inc<ExposedBack>().End();
            _openingFilter = world.Filter<FearOpening>().End();
            _doorFilter = world.Filter<Door>().Exc<Fridge>().Exc<Mailbox>().End();
            _refsPool = world.GetPool<PlayerRefs>();
            _illuminationPool = world.GetPool<Illumination>();
            _exposedPool = world.GetPool<ExposedBack>();
            _openingPool = world.GetPool<FearOpening>();
            _doorPool = world.GetPool<Door>();
            _blockedPool = world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                ref ExposedBack exposed = ref _exposedPool.Get(player);
                PlayerRefs refs = _refsPool.Get(player);

                bool dark = _illuminationPool.Get(player).Value < _config.ExposedBackMaxIllumination;
                bool exposedNow = dark && _blockedPool.Has(player) == false && refs.HeadTransform != null
                                  && HasOpeningBehind(refs.HeadTransform);

                exposed.Seconds = exposedNow ? exposed.Seconds + Time.deltaTime : 0f;
            }
        }

        private bool HasOpeningBehind(Transform head)
        {
            Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
                return false;

            Vector3 origin = head.position;

            foreach (int entity in _openingFilter)
            {
                if (IsBehind(origin, forward, _openingPool.Get(entity).Position))
                    return true;
            }

            foreach (int entity in _doorFilter)
            {
                ref Door door = ref _doorPool.Get(entity);
                if (door.IsOpen && door.Pivot != null && IsBehind(origin, forward, door.Pivot.position))
                    return true;
            }

            return false;
        }

        private bool IsBehind(Vector3 origin, Vector3 forward, Vector3 point)
        {
            Vector3 toPoint = Vector3.ProjectOnPlane(point - origin, Vector3.up);
            float distance = toPoint.magnitude;
            if (distance > _config.ExposedBackDistance || distance < 0.05f)
                return false;

            return Vector3.Angle(-forward, toPoint) <= _config.ExposedBackConeAngle;
        }
    }
}
