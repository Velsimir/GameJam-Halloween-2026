using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.ECS.Components.Scenario;
using Game.Scripts.ECS.Components.Unseen;
using Game.Scripts.ECS.Extensions;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Unseen
{
    public class UnseenChangeSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly RaycastHit[] _hits = new RaycastHit[16];

        private EcsFilter _changeFilter;
        private EcsFilter _playerFilter;
        private EcsFilter _activeTargetFilter;
        private EcsPool<UnseenChange> _poolChange;
        private EcsPool<UnseenChangeTriggered> _poolTriggered;
        private EcsPool<PlayerRefs> _poolRefs;
        private EcsPool<InputBlocked> _poolBlocked;
        private EcsPool<ScenarioTarget> _poolTarget;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _changeFilter = world.Filter<UnseenChange>().End();
            _playerFilter = world.Filter<PlayerTag>().Inc<PlayerRefs>().End();
            _activeTargetFilter = world.Filter<ScenarioTarget>().Inc<ScenarioActive>().End();
            _poolChange = world.GetPool<UnseenChange>();
            _poolTriggered = world.GetPool<UnseenChangeTriggered>();
            _poolRefs = world.GetPool<PlayerRefs>();
            _poolBlocked = world.GetPool<InputBlocked>();
            _poolTarget = world.GetPool<ScenarioTarget>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _playerFilter)
            {
                PlayerRefs refs = _poolRefs.Get(player);
                bool blocked = _poolBlocked.Has(player);
                Transform ignore = refs.CharacterController != null ? refs.CharacterController.transform : null;

                foreach (int entity in _changeFilter)
                {
                    ref UnseenChange change = ref _poolChange.Get(entity);

                    if (change.Applied && change.Repeat == false)
                        continue;

                    if (IsArmed(change.ActiveTargetId) == false)
                    {
                        change.UnseenTime = 0f;
                        continue;
                    }

                    bool seen = blocked == false && change.Target != null && change.Target.gameObject.activeInHierarchy &&
                                LineOfSight.CanSee(refs.HeadTransform, change.Target, change.Renderer,
                                    change.MaxDistance, change.ViewAngle, ignore, _hits);

                    if (seen)
                    {
                        change.SeenSinceApply = true;
                        change.UnseenTime = 0f;
                        continue;
                    }

                    if (change.SeenSinceApply == false && (change.Applied || change.RequireSeenFirst))
                        continue;

                    change.UnseenTime += Time.deltaTime;
                    if (change.UnseenTime < change.UnseenSeconds)
                        continue;

                    change.UnseenTime = 0f;
                    change.SeenSinceApply = false;
                    change.Applied = true;

                    if (_poolTriggered.Has(entity) == false)
                        _poolTriggered.Add(entity);
                }

                return;
            }
        }

        private bool IsArmed(string activeTargetId)
        {
            if (string.IsNullOrEmpty(activeTargetId))
                return true;

            foreach (int target in _activeTargetFilter)
            {
                if (_poolTarget.Get(target).Id == activeTargetId)
                    return true;
            }

            return false;
        }
    }
}
