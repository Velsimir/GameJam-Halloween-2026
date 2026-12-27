using Game.Scripts.ECS.Components.Audio;
using Leopotam.EcsLite;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ECS.Authoring
{
    [RequireComponent(typeof(Collider))]
    public class FootstepEchoZoneAuthoring : MonoBehaviour
    {
        [Inject] private IEcsWorldProvider _ecsWorldProvider;
        private EcsPackedEntity _entity;
        private bool _hasEntity;

        private void Start()
        {
            EcsWorld world = _ecsWorldProvider.World;
            int entity = world.NewEntity();
            world.GetPool<FootstepEchoZone>().Add(entity);
            _entity = world.PackEntity(entity);
            _hasEntity = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            SetInside(other, true);
        }

        private void OnTriggerExit(Collider other)
        {
            SetInside(other, false);
        }

        private void SetInside(Collider other, bool inside)
        {
            if (_hasEntity == false || _ecsWorldProvider == null || _ecsWorldProvider.IsAlive == false) return;
            if (other.GetComponentInParent<PlayerAuthoring>() == null) return;
            if (_entity.Unpack(_ecsWorldProvider.World, out int entity) == false) return;

            _ecsWorldProvider.World.GetPool<FootstepEchoZone>().Get(entity).Inside = inside;
        }

        private void OnDestroy()
        {
            if (_hasEntity == false || _ecsWorldProvider == null || _ecsWorldProvider.IsAlive == false) return;

            if (_entity.Unpack(_ecsWorldProvider.World, out int entity))
                _ecsWorldProvider.World.DelEntity(entity);
        }
    }
}
