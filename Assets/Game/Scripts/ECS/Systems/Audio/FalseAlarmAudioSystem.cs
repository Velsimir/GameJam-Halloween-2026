using Game.Scripts.Configs;
using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Audio
{
    public class FalseAlarmAudioSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly AudioConfig _audioConfig;
        private readonly FearConfig _fearConfig;
        private readonly IAudioService _audio;

        private EcsFilter _requestFilter;
        private EcsFilter _playerFilter;
        private EcsPool<PlayerRefs> _poolRefs;

        public FalseAlarmAudioSystem(AudioConfig audioConfig, FearConfig fearConfig, IAudioService audio)
        {
            _audioConfig = audioConfig;
            _fearConfig = fearConfig;
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _requestFilter = world.Filter<FalseAlarmRequest>().End();
            _playerFilter = world.Filter<PlayerTag>().Inc<PlayerRefs>().End();
            _poolRefs = world.GetPool<PlayerRefs>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                PlayerRefs refs = _poolRefs.Get(player);
                Transform view = refs.CameraView != null ? refs.CameraView : refs.HeadTransform;

                foreach (int request in _requestFilter)
                {
                    Vector3 position = AudioPlacement.BehindView(view, _fearConfig.FalseAlarmConeAngle,
                        _fearConfig.FalseAlarmDistanceMin, _fearConfig.FalseAlarmDistanceMax, _fearConfig.FalseAlarmVerticalScale);
                    _audio.PlayAt(_audioConfig.FalseAlarm, position, _fearConfig.FalseAlarmVolume);
                }

                return;
            }
        }
    }
}
