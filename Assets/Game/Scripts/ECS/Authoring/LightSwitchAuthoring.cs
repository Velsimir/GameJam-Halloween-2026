using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Lighting;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Authoring
{
    public class LightSwitchAuthoring : InteractionObjectAuthoring
    {
        [SerializeField] private Light[] _lights;
        [SerializeField] private SoundDefinition _clickSound;
        [SerializeField] private string _onPromptKey = "ui.interact.light_on";
        [SerializeField] private string _offPromptKey = "ui.interact.light_off";

        protected override string DefaultPromptKey => IsAnyLightOn() ? _offPromptKey : _onPromptKey;

        protected override void AddSpecificTag(EcsWorld world, int entity)
        {
            ref LightSwitch lightSwitch = ref world.GetPool<LightSwitch>().Add(entity);
            lightSwitch.Lights = _lights;
            lightSwitch.Point = transform;
            lightSwitch.IsOn = IsAnyLightOn();
            lightSwitch.ClickSound = _clickSound;
            lightSwitch.OnPromptKey = _onPromptKey;
            lightSwitch.OffPromptKey = _offPromptKey;
        }

        private bool IsAnyLightOn()
        {
            if (_lights == null) return false;

            foreach (Light light in _lights)
            {
                if (light != null && light.enabled && light.gameObject.activeInHierarchy)
                    return true;
            }

            return false;
        }
    }
}
