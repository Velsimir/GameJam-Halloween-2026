using Game.Scripts.ECS.Components.Fear;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ECS.Authoring
{
    [RequireComponent(typeof(Collider))]
    public class ScareZoneAuthoring : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float _strength = 1f;
        [SerializeField, Tooltip("Три фазы: тишина → удар → хвост")] private bool _prepare;
        [SerializeField, Tooltip("Не учитывать кулдаун скримеров")] private bool _ignoreCooldown;

        [Inject] private IEcsWorldProvider _ecsWorldProvider;

        private void OnTriggerEnter(Collider other)
        {
            if (_ecsWorldProvider == null) return;
            if (other.GetComponentInParent<PlayerAuthoring>() == null) return;

            var world = _ecsWorldProvider.World;
            ref ScareRequest request = ref world.GetPool<ScareRequest>().Add(world.NewEntity());
            request.Strength = _strength;
            request.Prepare = _prepare;
            request.IgnoreBudget = _ignoreCooldown;
        }
    }
}
