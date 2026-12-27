using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Peepholes;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.ECS.Systems.Peepholes
{
    public class PeepholeCameraSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private const float VolumePriority = 100f;

        private readonly PeepholeConfig _config;

        private EcsWorld _world;
        private EcsFilter _peepholeFilter;
        private EcsFilter _viewingFilter;
        private EcsPool<Peephole> _poolPeephole;
        private EcsPool<PeepholeViewing> _poolViewing;
        private VolumeProfile _profile;
        private Volume _volume;

        public PeepholeCameraSystem(PeepholeConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _peepholeFilter = _world.Filter<Peephole>().End();
            _viewingFilter = _world.Filter<PlayerTag>().Inc<PeepholeViewing>().End();
            _poolPeephole = _world.GetPool<Peephole>();
            _poolViewing = _world.GetPool<PeepholeViewing>();

            CreateVolume();
        }

        public void Run(IEcsSystems systems)
        {
            int active = -1;
            float yaw = 0f;
            float pitch = 0f;

            foreach (int player in _viewingFilter)
            {
                ref var viewing = ref _poolViewing.Get(player);
                if (viewing.Peephole.Unpack(_world, out active) == false)
                    active = -1;

                yaw = viewing.Yaw;
                pitch = viewing.Pitch;
                break;
            }

            foreach (int entity in _peepholeFilter)
            {
                ref var peephole = ref _poolPeephole.Get(entity);
                if (peephole.Camera == null) continue;

                bool on = entity == active;
                if (peephole.Camera.enabled != on)
                {
                    peephole.Camera.fieldOfView = _config.FieldOfView;
                    peephole.Camera.enabled = on;
                }

                if (on)
                    peephole.Camera.transform.localRotation = peephole.BaseRotation * Quaternion.Euler(pitch, yaw, 0f);
            }

            if (_volume != null)
                _volume.weight = active >= 0 ? 1f : 0f;
        }

        public void Destroy(IEcsSystems systems)
        {
            if (_volume != null)
                Object.Destroy(_volume.gameObject);

            if (_profile != null)
                Object.Destroy(_profile);
        }

        private void CreateVolume()
        {
            _profile = ScriptableObject.CreateInstance<VolumeProfile>();

            LensDistortion lens = _profile.Add<LensDistortion>();
            lens.intensity.Override(_config.Distortion);
            lens.scale.Override(_config.DistortionScale);

            Vignette vignette = _profile.Add<Vignette>();
            vignette.color.Override(Color.black);
            vignette.intensity.Override(_config.VignetteIntensity);
            vignette.smoothness.Override(_config.VignetteSmoothness);
            vignette.rounded.Override(true);

            var volumeObject = new GameObject("PeepholeVolume");
            _volume = volumeObject.AddComponent<Volume>();
            _volume.isGlobal = true;
            _volume.priority = VolumePriority;
            _volume.weight = 0f;
            _volume.sharedProfile = _profile;
        }
    }
}
