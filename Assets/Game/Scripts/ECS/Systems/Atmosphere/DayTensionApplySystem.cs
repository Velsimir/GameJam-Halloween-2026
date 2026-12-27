using Game.Scripts.Configs;
using Game.Scripts.Rendering.VHS;
using Game.Scripts.Views;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Atmosphere
{
    public class DayTensionApplySystem : IEcsInitSystem
    {
        private readonly AtmosphereConfig _config;
        private readonly float _tension;

        public DayTensionApplySystem(AtmosphereConfig config, float tension)
        {
            _config = config;
            _tension = Mathf.Clamp01(tension);
        }

        public void Init(IEcsSystems systems)
        {
            if (_config == null)
                return;

            foreach (VhsBoost boost in Object.FindObjectsByType<VhsBoost>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                boost.SetBaseline(_config.VhsWeight(_tension));

            float speed = _config.FlickerSpeed(_tension);
            float depth = _config.FlickerDepth(_tension);
            float dropout = _config.FlickerDropout(_tension);

            foreach (LightFlicker flicker in Object.FindObjectsByType<LightFlicker>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                flicker.SetTension(speed, depth, dropout);
        }
    }
}
