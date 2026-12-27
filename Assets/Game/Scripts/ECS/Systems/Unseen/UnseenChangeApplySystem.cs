using Game.Scripts.ECS.Components.Doors;
using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Unseen;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Unseen
{
    public class UnseenChangeApplySystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IAudioService _audio;

        private EcsWorld _world;
        private EcsFilter _filter;
        private EcsPool<UnseenChangeEffect> _poolEffect;
        private EcsPool<Door> _poolDoor;
        private EcsPool<Acting> _poolActing;
        private EcsPool<InteractionPrompt> _poolPrompt;

        public UnseenChangeApplySystem(IAudioService audio)
        {
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _filter = _world.Filter<UnseenChangeTriggered>().Inc<UnseenChangeEffect>().End();
            _poolEffect = _world.GetPool<UnseenChangeEffect>();
            _poolDoor = _world.GetPool<Door>();
            _poolActing = _world.GetPool<Acting>();
            _poolPrompt = _world.GetPool<InteractionPrompt>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref UnseenChangeEffect effect = ref _poolEffect.Get(entity);
                bool revert = effect.Alternate && effect.Changed;

                if (effect.ToggleObject != null)
                    effect.ToggleObject.SetActive(revert ? !effect.ToggleActive : effect.ToggleActive);

                if (effect.MoveObject != null)
                {
                    effect.MoveObject.SetPositionAndRotation(
                        revert ? effect.FromPosition : effect.ToPosition,
                        revert ? effect.FromRotation : effect.ToRotation);
                }

                if (effect.Light != null)
                    effect.Light.enabled = revert ? !effect.LightOn : effect.LightOn;

                if (effect.Door != null)
                    ApplyDoor(effect.Door.Entity, revert, effect.DoorAngle);

                if (effect.Sound != null)
                    _audio.PlayAt(effect.Sound, SoundPoint(effect));

                effect.Changed = effect.Alternate ? !effect.Changed : true;
            }
        }

        private void ApplyDoor(EcsPackedEntity packed, bool close, float angle)
        {
            if (packed.Unpack(_world, out int doorEntity) == false || _poolDoor.Has(doorEntity) == false)
                return;

            if (_poolActing.Has(doorEntity))
                return;

            ref Door door = ref _poolDoor.Get(doorEntity);

            if (close == false && door.IsOpen)
                return;

            door.CurrentAngle = close ? door.CloseAngle : angle;
            door.IsOpen = close == false;
            door.Pivot.localRotation = door.InitialRotation * Quaternion.Euler(0f, door.CurrentAngle, 0f);

            if (_poolPrompt.Has(doorEntity))
                _poolPrompt.Get(doorEntity).Key = door.IsOpen ? door.ClosePromptKey : door.OpenPromptKey;
        }

        private static Vector3 SoundPoint(UnseenChangeEffect effect)
        {
            if (effect.Door != null) return effect.Door.transform.position;
            if (effect.MoveObject != null) return effect.MoveObject.position;
            if (effect.ToggleObject != null) return effect.ToggleObject.transform.position;
            return effect.Light != null ? effect.Light.transform.position : Vector3.zero;
        }
    }
}
