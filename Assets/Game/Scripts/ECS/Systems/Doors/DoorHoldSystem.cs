using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Doors;
using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Doors
{
    public class DoorHoldSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly DoorConfig _config;
        private readonly IAudioService _audio;

        private EcsFilter _holdFilter;
        private EcsFilter _playerFilter;
        private EcsPool<DoorHold> _poolHold;
        private EcsPool<Door> _poolDoor;
        private EcsPool<InteractInput> _poolInput;
        private EcsPool<Focused> _poolFocused;
        private EcsPool<Acting> _poolActing;
        private EcsPool<InteractionPrompt> _poolPrompt;

        public DoorHoldSystem(DoorConfig config, IAudioService audio)
        {
            _config = config;
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _holdFilter = world.Filter<DoorHold>().Inc<Door>().End();
            _playerFilter = world.Filter<PlayerTag>().Inc<InteractInput>().End();
            _poolHold = world.GetPool<DoorHold>();
            _poolDoor = world.GetPool<Door>();
            _poolInput = world.GetPool<InteractInput>();
            _poolFocused = world.GetPool<Focused>();
            _poolActing = world.GetPool<Acting>();
            _poolPrompt = world.GetPool<InteractionPrompt>();
        }

        public void Run(IEcsSystems systems)
        {
            bool held = IsHeld();

            foreach (int entity in _holdFilter)
            {
                ref var hold = ref _poolHold.Get(entity);
                ref var door = ref _poolDoor.Get(entity);
                hold.Time += Time.deltaTime;

                if (held == false)
                {
                    if (hold.Creeping == false)
                        Toggle(entity, ref door);

                    _poolHold.Del(entity);
                    continue;
                }

                if (hold.Creeping == false)
                {
                    if (hold.Time < _config.HoldThreshold)
                        continue;

                    hold.Creeping = true;
                    if (_poolActing.Has(entity))
                        _poolActing.Del(entity);
                }

                if (_poolFocused.Has(entity))
                    Creep(entity, ref door);
            }
        }

        private bool IsHeld()
        {
            foreach (int player in _playerFilter)
                return _poolInput.Get(player).IsInteractHeld;

            return false;
        }

        private void Creep(int entity, ref Door door)
        {
            door.CurrentAngle = Mathf.MoveTowardsAngle(door.CurrentAngle, door.OpenAngle, _config.CreepSpeed * Time.deltaTime);
            door.Pivot.localRotation = door.InitialRotation * Quaternion.Euler(0, door.CurrentAngle, 0);

            bool isOpen = Mathf.Approximately(Mathf.DeltaAngle(door.CurrentAngle, door.CloseAngle), 0f) == false;
            if (isOpen == door.IsOpen)
                return;

            door.IsOpen = isOpen;
            if (_poolPrompt.Has(entity))
                _poolPrompt.Get(entity).Key = door.IsOpen ? door.ClosePromptKey : door.OpenPromptKey;
        }

        private void Toggle(int entity, ref Door door)
        {
            door.IsOpen = !door.IsOpen;
            _audio.PlayOn(door.IsOpen ? door.OpenSound : door.CloseSound, door.Pivot);

            if (_poolPrompt.Has(entity))
                _poolPrompt.Get(entity).Key = door.IsOpen ? door.ClosePromptKey : door.OpenPromptKey;

            if (_poolActing.Has(entity) == false)
                _poolActing.Add(entity);
        }
    }
}
