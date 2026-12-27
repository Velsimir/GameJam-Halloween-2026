using Game.Scripts.ECS.Components.Fear;
using Leopotam.EcsLite;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ECS.Authoring
{
    [RequireComponent(typeof(Collider))]
    public class SafeZoneAuthoring : MonoBehaviour
    {
        [SerializeField, Min(1f), Tooltip("Во сколько раз быстрее спадает страх внутри зоны")] private float _decayMultiplier = 2.5f;

        [Inject] private IEcsWorldProvider _ecsWorldProvider;
        private EcsPackedEntity _entity;
        private bool _hasEntity;

        private void Start()
        {
            EcsWorld world = _ecsWorldProvider.World;
            int entity = world.NewEntity();
            _entity = world.PackEntity(entity);
            _hasEntity = true;

            ref SafeZone zone = ref world.GetPool<SafeZone>().Add(entity);
            zone.Area = GetComponent<Collider>().bounds;
            zone.DecayMultiplier = _decayMultiplier;
        }

        private void OnDestroy()
        {
            if (_hasEntity == false || _ecsWorldProvider == null || _ecsWorldProvider.IsAlive == false) return;
            if (_entity.Unpack(_ecsWorldProvider.World, out int entity))
                _ecsWorldProvider.World.DelEntity(entity);
        }
    }
}
