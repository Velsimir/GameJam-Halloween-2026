using Game.Scripts.Configs;
using Game.Scripts.ECS.Components;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Movement;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems
{
    public class FirstPersonLookRotationSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly PlayerConfig _playerConfig;

        private EcsFilter _filter;
        private EcsPool<MouseInputDirection> _poolMouseInput;
        private EcsPool<PlayerRefs> _poolPlayerRef;
        private EcsPool<LookRotation> _poolLookRotation;
        private EcsPool<FearEffects> _poolFearEffects;
        private EcsPool<LookInertia> _poolInertia;
        private EcsPool<InputBlocked> _poolBlocked;

        public FirstPersonLookRotationSystem(PlayerConfig playerConfig)
        {
            _playerConfig = playerConfig;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<PlayerRefs>().Inc<MouseInputDirection>().Inc<LookRotation>().End();
            _poolMouseInput = world.GetPool<MouseInputDirection>();
            _poolPlayerRef = world.GetPool<PlayerRefs>();
            _poolLookRotation = world.GetPool<LookRotation>();
            _poolFearEffects = world.GetPool<FearEffects>();
            _poolInertia = world.GetPool<LookInertia>();
            _poolBlocked = world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref var mouseInput = ref _poolMouseInput.Get(entity);
                ref var playerRef = ref _poolPlayerRef.Get(entity);
                ref var lLookRotation = ref _poolLookRotation.Get(entity);
                
                Vector2 delta = new Vector2(mouseInput.Direction.x * _playerConfig.MouseSensitivityX,
                    mouseInput.Direction.y * _playerConfig.MouseSensitivityY);

                if (_poolInertia.Has(entity))
                    delta = ApplyInertia(entity, delta);

                Rotate(delta, ref playerRef, ref lLookRotation);
            }
        }

        private Vector2 ApplyInertia(int entity, Vector2 delta)
        {
            ref LookInertia inertia = ref _poolInertia.Get(entity);
            float lag = _poolFearEffects.Has(entity) ? _poolFearEffects.Get(entity).LookLag : 0f;
            float dt = Time.deltaTime;

            if (_poolBlocked.Has(entity) || lag <= 0.001f || dt <= 0f)
            {
                inertia.Velocity = Vector2.zero;
                return delta;
            }

            float blend = 1f - Mathf.Exp(-dt / lag);
            inertia.Velocity = Vector2.Lerp(inertia.Velocity, delta / dt, blend);
            return inertia.Velocity * dt;
        }

        private void Rotate(Vector2 delta, ref PlayerRefs playerRef, ref LookRotation lookRotation)
        {
            float mouseX = delta.x;
            float mouseY = delta.y;
                
            lookRotation.Pitch -= mouseY;
            lookRotation.Pitch = Mathf.Clamp(lookRotation.Pitch, _playerConfig.MinRotationX, _playerConfig.MaxRotationX);
            lookRotation.Yaw += mouseX;
            
            playerRef.HeadTransform.localEulerAngles = new Vector3(lookRotation.Pitch, 0f, 0f);
            playerRef.CharacterController.transform.localEulerAngles = new Vector3(0f, lookRotation.Yaw, 0f);
        }
    }
}