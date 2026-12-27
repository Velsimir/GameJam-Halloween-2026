using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Audio;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Audio
{
    public class FootstepEchoAudioSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly AudioConfig _config;
        private readonly IAudioService _audio;

        private EcsWorld _world;
        private EcsFilter _pendingFilter;
        private EcsFilter _playerFilter;
        private EcsPool<FootstepEchoPending> _poolPending;
        private EcsPool<PlayerRefs> _poolRefs;

        public FootstepEchoAudioSystem(AudioConfig config, IAudioService audio)
        {
            _config = config;
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _pendingFilter = _world.Filter<FootstepEchoPending>().End();
            _playerFilter = _world.Filter<PlayerTag>().Inc<PlayerRefs>().End();
            _poolPending = _world.GetPool<FootstepEchoPending>();
            _poolRefs = _world.GetPool<PlayerRefs>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                PlayerRefs refs = _poolRefs.Get(player);

                foreach (int entity in _pendingFilter)
                {
                    ref FootstepEchoPending pending = ref _poolPending.Get(entity);
                    pending.Delay -= Time.deltaTime;
                    if (pending.Delay > 0f)
                        continue;

                    _audio.PlayAt(_config.EchoSound, EchoPosition(refs, pending.Left), _config.EchoVolume, _config.EchoPitch);
                    _world.DelEntity(entity);
                }

                return;
            }
        }

        private Vector3 EchoPosition(PlayerRefs refs, bool left)
        {
            Transform body = refs.CharacterController != null ? refs.CharacterController.transform : refs.HeadTransform;
            Vector3 forward = Vector3.ProjectOnPlane(refs.HeadTransform.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.ProjectOnPlane(body.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
            forward.Normalize();

            Vector3 right = Vector3.Cross(Vector3.up, forward);
            float side = left ? -_config.EchoSideOffset : _config.EchoSideOffset;
            return body.position - forward * _config.EchoDistance + right * side;
        }
    }
}
