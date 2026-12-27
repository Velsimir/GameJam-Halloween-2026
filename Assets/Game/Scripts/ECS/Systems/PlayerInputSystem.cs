using Game.Scripts.ECS.Components.DayObjects;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Movement;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Input;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems
{
    public class PlayerInputSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IInputService _inputService;

        private EcsFilter _filter;
        private EcsPool<HorizontalMovement> _horizontalPool;
        private EcsPool<MouseInputDirection> _lookPool;
        private EcsPool<InteractInput> _interactPool;
        private EcsPool<InputBlocked> _blockedPool;
        private EcsPool<InteractWhenBlocked> _interactWhenBlockedPool;
        private bool _interactWasPressed;

        public PlayerInputSystem(IInputService inputService)
        {
            _inputService = inputService;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<HorizontalMovement>().Inc<MouseInputDirection>().Inc<InteractInput>().End();
            _horizontalPool = world.GetPool<HorizontalMovement>();
            _lookPool = world.GetPool<MouseInputDirection>();
            _interactPool = world.GetPool<InteractInput>();
            _blockedPool = world.GetPool<InputBlocked>();
            _interactWhenBlockedPool = world.GetPool<InteractWhenBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            bool isPressed = _inputService.Interact.CurrentValue;
            bool justPressed = isPressed && _interactWasPressed == false;
            _interactWasPressed = isPressed;
            
            foreach (int entity in _filter)
            {
                bool blocked = _blockedPool.Has(entity);
                ref HorizontalMovement horizontalMovement = ref _horizontalPool.Get(entity);
                ref MouseInputDirection mouseInputDirection = ref _lookPool.Get(entity);

                mouseInputDirection.Direction = blocked ? Vector2.zero : _inputService.Look.CurrentValue;
                horizontalMovement.Direction = blocked ? Vector2.zero : _inputService.Move.CurrentValue;

                ref InteractInput interactInput = ref _interactPool.Get(entity);
                bool canInteract = blocked == false || _interactWhenBlockedPool.Has(entity);
                interactInput.IsInteractPressed = canInteract && justPressed;
                interactInput.IsInteractHeld = canInteract && isPressed;
            }
        }
    }
}