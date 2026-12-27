using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Peepholes;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Authoring
{
    public class PeepholeAuthoring : InteractionObjectAuthoring
    {
        [SerializeField] private Camera _viewCamera;
        [SerializeField] private SoundDefinition _enterSound;

        protected override string DefaultPromptKey => "ui.interact.peephole";

        protected override void AddSpecificTag(EcsWorld world, int entity)
        {
            ref var peephole = ref world.GetPool<Peephole>().Add(entity);
            peephole.Camera = _viewCamera;
            peephole.BaseRotation = _viewCamera.transform.localRotation;
            peephole.EnterSound = _enterSound;
            _viewCamera.enabled = false;
        }
    }
}
