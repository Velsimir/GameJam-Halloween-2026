using Game.Scripts.Configs;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.ECS.Systems.Fear
{
    public class ScareSequenceSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly FearConfig _config;

        private EcsWorld _world;
        private EcsFilter _requestFilter;
        private EcsFilter _playerFilter;
        private EcsFilter _sequenceFilter;
        private EcsPool<ScareRequest> _poolRequest;
        private EcsPool<ScareSequence> _poolSequence;
        private EcsPool<ScarePhaseChanged> _poolChanged;

        public ScareSequenceSystem(FearConfig config)
        {
            _config = config;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _requestFilter = _world.Filter<ScareRequest>().Exc<ScareSuppressed>().End();
            _playerFilter = _world.Filter<PlayerTag>().End();
            _sequenceFilter = _world.Filter<PlayerTag>().Inc<ScareSequence>().End();
            _poolRequest = _world.GetPool<ScareRequest>();
            _poolSequence = _world.GetPool<ScareSequence>();
            _poolChanged = _world.GetPool<ScarePhaseChanged>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _sequenceFilter)
                Advance(player);

            foreach (int request in _requestFilter)
            {
                ScareRequest data = _poolRequest.Get(request);
                if (data.Prepare == false)
                    continue;

                foreach (int player in _playerFilter)
                {
                    if (_poolSequence.Has(player))
                        continue;

                    ref ScareSequence sequence = ref _poolSequence.Add(player);
                    sequence.Phase = ScarePhase.Silence;
                    sequence.Elapsed = 0f;
                    sequence.Strength = data.Strength;
                    Signal(player, ScareCue.SilenceStarted);
                }
            }
        }

        private void Advance(int player)
        {
            ref ScareSequence sequence = ref _poolSequence.Get(player);
            sequence.Elapsed += Time.deltaTime;

            if (sequence.Phase == ScarePhase.Silence)
            {
                if (sequence.Elapsed < _config.SilenceDuration)
                    return;

                sequence.Phase = ScarePhase.Tail;
                sequence.Elapsed = 0f;

                ref ScareRequest strike = ref _poolRequest.Add(_world.NewEntity());
                strike.Strength = sequence.Strength;
                strike.IgnoreBudget = true;
                Signal(player, ScareCue.Struck);
                return;
            }

            if (sequence.Elapsed < _config.TailDuration)
                return;

            _poolSequence.Del(player);
            Signal(player, ScareCue.Ended);
        }

        private void Signal(int player, ScareCue cue)
        {
            if (_poolChanged.Has(player) == false)
                _poolChanged.Add(player);

            _poolChanged.Get(player).Cue = cue;
        }
    }
}
