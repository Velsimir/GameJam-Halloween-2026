using Game.Scripts.ECS.Components.Fear;
using Leopotam.EcsLite;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ECS.Authoring
{
    public class FearOpeningAuthoring : MonoBehaviour
    {
        [Inject] private IEcsWorldProvider _ecsWorldProvider;
        private EcsPackedEntity _entity;
        private bool _hasEntity;

        private void Start()
        {
            EcsWorld world = _ecsWorldProvider.World;
            int entity = world.NewEntity();
            _entity = world.PackEntity(entity);
            _hasEntity = true;
            world.GetPool<FearOpening>().Add(entity).Position = transform.position;
        }

        private void OnDestroy()
        {
            if (_hasEntity == false || _ecsWorldProvider == null || _ecsWorldProvider.IsAlive == false) return;
            if (_entity.Unpack(_ecsWorldProvider.World, out int entity))
                _ecsWorldProvider.World.DelEntity(entity);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.4f, 0.1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}
