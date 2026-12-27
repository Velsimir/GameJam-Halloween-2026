using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Peepholes;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Input;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Peepholes
{
    public class PeepholeViewSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IInputService _input;
        private readonly PeepholeConfig _config;

        private EcsWorld _world;
        private EcsFilter _filter;
        private EcsPool<PeepholeViewing> _poolViewing;
        private EcsPool<InputBlocked> _poolBlocked;
        private bool _interactWasPressed;
        private bool _cancelWasPressed;

        public PeepholeViewSystem(IInputService input, PeepholeConfig config)
        {
            _input = input;
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _filter = _world.Filter<PlayerTag>().Inc<PeepholeViewing>().End();
            _poolViewing = _world.GetPool<PeepholeViewing>();
            _poolBlocked = _world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            bool interactPressed = _input.Interact.CurrentValue;
            bool cancelPressed = _input.Cancel.CurrentValue;
            bool exitRequested = (interactPressed && _interactWasPressed == false) || (cancelPressed && _cancelWasPressed == false);
            _interactWasPressed = interactPressed;
            _cancelWasPressed = cancelPressed;

            foreach (int player in _filter)
            {
                ref var viewing = ref _poolViewing.Get(player);

                if (exitRequested || viewing.Peephole.Unpack(_world, out _) == false)
                {
                    Exit(player, viewing.AddedBlock);
                    continue;
                }

                Vector2 look = _input.Look.CurrentValue;
                viewing.Yaw = Mathf.Clamp(viewing.Yaw + look.x * _config.SensitivityX, -_config.MaxYaw, _config.MaxYaw);
                viewing.Pitch = Mathf.Clamp(viewing.Pitch - look.y * _config.SensitivityY, -_config.MaxPitch, _config.MaxPitch);
            }
        }

        private void Exit(int player, bool addedBlock)
        {
            _poolViewing.Del(player);

            if (addedBlock && _poolBlocked.Has(player))
                _poolBlocked.Del(player);
        }
    }
}
