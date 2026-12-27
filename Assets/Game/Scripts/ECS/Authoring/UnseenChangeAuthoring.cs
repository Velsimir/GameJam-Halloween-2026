using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Unseen;
using Leopotam.EcsLite;
using UnityEngine;
using Zenject;

namespace Game.Scripts.ECS.Authoring
{
    public class UnseenChangeAuthoring : MonoBehaviour
    {
        [Header("Watch")]
        [SerializeField, Tooltip("Пусто = этот объект")] private GameObject _target;
        [SerializeField, Min(0.1f)] private float _unseenSeconds = 2f;
        [SerializeField, Min(0.5f)] private float _maxDistance = 25f;
        [SerializeField, Range(5f, 90f)] private float _viewAngle = 60f;
        [SerializeField, Tooltip("Первое изменение — только после того, как цель увидели")] private bool _requireSeenFirst = true;

        [Header("Mode")]
        [SerializeField, Tooltip("Срабатывать каждый раз, когда цель увидели и снова потеряли из виду")] private bool _repeat;
        [SerializeField, Tooltip("При повторе чередовать изменение и исходное состояние")] private bool _alternate;
        [SerializeField, Tooltip("Работает, только пока цель шага с этим Id ScenarioActive; пусто = всегда")] private string _activeTargetId;

        [Header("Change")]
        [SerializeField] private GameObject _toggleObject;
        [SerializeField] private bool _toggleActive = true;
        [SerializeField] private Transform _moveObject;
        [SerializeField] private Transform _movePose;
        [SerializeField] private Light _light;
        [SerializeField] private bool _lightOn = true;
        [SerializeField] private DoorAuthoring _door;
        [SerializeField] private float _doorAngle = 25f;
        [SerializeField] private SoundDefinition _sound;

        [Inject] private IEcsWorldProvider _ecsWorldProvider;

        private EcsPackedEntity _entity;
        private bool _hasEntity;

        private void Start()
        {
            GameObject target = _target != null ? _target : gameObject;
            EcsWorld world = _ecsWorldProvider.World;
            int entity = world.NewEntity();

            ref UnseenChange change = ref world.GetPool<UnseenChange>().Add(entity);
            change.Target = target.transform;
            change.Renderer = target.GetComponentInChildren<Renderer>(true);
            change.MaxDistance = _maxDistance;
            change.ViewAngle = _viewAngle;
            change.UnseenSeconds = _unseenSeconds;
            change.Repeat = _repeat;
            change.RequireSeenFirst = _requireSeenFirst;
            change.ActiveTargetId = _activeTargetId;

            ref UnseenChangeEffect effect = ref world.GetPool<UnseenChangeEffect>().Add(entity);
            effect.ToggleObject = _toggleObject;
            effect.ToggleActive = _toggleActive;
            effect.Light = _light;
            effect.LightOn = _lightOn;
            effect.Door = _door;
            effect.DoorAngle = _doorAngle;
            effect.Sound = _sound;
            effect.Alternate = _repeat && _alternate;

            if (_moveObject != null && _movePose != null)
            {
                effect.MoveObject = _moveObject;
                effect.FromPosition = _moveObject.position;
                effect.FromRotation = _moveObject.rotation;
                effect.ToPosition = _movePose.position;
                effect.ToRotation = _movePose.rotation;
            }

            _entity = world.PackEntity(entity);
            _hasEntity = true;
        }

        private void OnDestroy()
        {
            if (_hasEntity == false || _ecsWorldProvider == null || _ecsWorldProvider.IsAlive == false) return;

            if (_entity.Unpack(_ecsWorldProvider.World, out int entity))
                _ecsWorldProvider.World.DelEntity(entity);
        }
    }
}
