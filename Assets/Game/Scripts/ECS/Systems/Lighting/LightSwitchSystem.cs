using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Lighting;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Lighting
{
    public class LightSwitchSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IAudioService _audio;

        private EcsFilter _filter;
        private EcsPool<LightSwitch> _switchPool;
        private EcsPool<InteractionPrompt> _promptPool;

        public LightSwitchSystem(IAudioService audio)
        {
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<LightSwitch>().Inc<InteractionRequest>().End();
            _switchPool = world.GetPool<LightSwitch>();
            _promptPool = world.GetPool<InteractionPrompt>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref LightSwitch lightSwitch = ref _switchPool.Get(entity);
                lightSwitch.IsOn = !lightSwitch.IsOn;

                if (lightSwitch.Lights != null)
                {
                    foreach (Light light in lightSwitch.Lights)
                    {
                        if (light != null)
                            light.enabled = lightSwitch.IsOn;
                    }
                }

                _audio.PlayOn(lightSwitch.ClickSound, lightSwitch.Point);

                if (_promptPool.Has(entity))
                    _promptPool.Get(entity).Key = lightSwitch.IsOn ? lightSwitch.OffPromptKey : lightSwitch.OnPromptKey;
            }
        }
    }
}
