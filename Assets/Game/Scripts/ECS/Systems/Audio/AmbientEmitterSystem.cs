using Game.Scripts.Configs;
using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Audio;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Audio
{
    public class AmbientEmitterSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _fearConfig;
        private readonly IAudioService _audio;
        private readonly int _day;
        private readonly float _intervalScale;

        private EcsFilter _emitterFilter;
        private EcsFilter _playerFilter;
        private EcsPool<AmbientEmitter> _poolEmitter;
        private EcsPool<PlayerRefs> _poolRefs;
        private EcsPool<FearFactor> _poolFear;

        public AmbientEmitterSystem(FearConfig fearConfig, IAudioService audio, int day, float intervalScale = 1f)
        {
            _intervalScale = intervalScale > 0f ? intervalScale : 1f;
            _fearConfig = fearConfig;
            _audio = audio;
            _day = day;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _emitterFilter = world.Filter<AmbientEmitter>().End();
            _playerFilter = world.Filter<PlayerTag>().Inc<PlayerRefs>().End();
            _poolEmitter = world.GetPool<AmbientEmitter>();
            _poolRefs = world.GetPool<PlayerRefs>();
            _poolFear = world.GetPool<FearFactor>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                PlayerRefs refs = _poolRefs.Get(player);
                Transform head = refs.HeadTransform;
                Transform view = refs.CameraView != null ? refs.CameraView : head;
                float fear = _poolFear.Has(player)
                    ? Mathf.Clamp01(_poolFear.Get(player).Value / Mathf.Max(0.0001f, _fearConfig.MaxValue))
                    : 0f;

                foreach (int entity in _emitterFilter)
                    Tick(ref _poolEmitter.Get(entity), head, view, fear);

                return;
            }
        }

        private void Tick(ref AmbientEmitter emitter, Transform head, Transform view, float fear)
        {
            AmbientEmitterProfile profile = emitter.Profile;
            if (emitter.Inside == false || _day < profile.MinDay)
            {
                emitter.Timer = -1f;
                return;
            }

            if (emitter.Timer < 0f)
                emitter.Timer = RollInterval(profile, fear) * _intervalScale;

            emitter.Timer -= Time.deltaTime;
            if (emitter.Timer > 0f) return;

            emitter.Timer = RollInterval(profile, fear) * _intervalScale;
            Emit(profile, emitter.Point, head, view);
        }

        private void Emit(AmbientEmitterProfile profile, Transform point, Transform head, Transform view)
        {
            if (profile.Mode == AmbientEmitterMode.AtPoint)
            {
                _audio.PlayAt(profile.Sound, point.position);
                return;
            }

            if (profile.Mode == AmbientEmitterMode.BehindCamera)
            {
                _audio.PlayAt(profile.Sound, AudioPlacement.BehindView(view, profile.ConeAngle,
                    profile.DistanceMin, profile.DistanceMax, profile.VerticalScale));
                return;
            }

            Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;

            float angle = Random.Range(profile.AngleMin, profile.AngleMax) * (Random.value < 0.5f ? -1f : 1f);
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * forward.normalized;
            Vector3 position = head.position + direction * Random.Range(profile.DistanceMin, profile.DistanceMax);
            _audio.PlayAt(profile.Sound, position);
        }

        private static float RollInterval(AmbientEmitterProfile profile, float fear)
        {
            float interval = Random.Range(profile.IntervalMin, profile.IntervalMax);
            return interval * Mathf.Lerp(1f, profile.FearIntervalScale, fear);
        }
    }
}
