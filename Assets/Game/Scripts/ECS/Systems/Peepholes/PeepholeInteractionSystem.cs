using Game.Scripts.ECS.Components.Input;
using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Peepholes;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Peepholes
{
    public class PeepholeInteractionSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly IAudioService _audio;

        private EcsWorld _world;
        private EcsFilter _requestFilter;
        private EcsFilter _playerFilter;
        private EcsPool<Peephole> _poolPeephole;
        private EcsPool<PeepholeViewing> _poolViewing;
        private EcsPool<InputBlocked> _poolBlocked;

        public PeepholeInteractionSystem(IAudioService audio)
        {
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _requestFilter = _world.Filter<Peephole>().Inc<InteractionRequest>().End();
            _playerFilter = _world.Filter<PlayerTag>().Exc<PeepholeViewing>().End();
            _poolPeephole = _world.GetPool<Peephole>();
            _poolViewing = _world.GetPool<PeepholeViewing>();
            _poolBlocked = _world.GetPool<InputBlocked>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int peephole in _requestFilter)
            {
                foreach (int player in _playerFilter)
                {
                    ref var viewing = ref _poolViewing.Add(player);
                    viewing.Peephole = _world.PackEntity(peephole);
                    viewing.AddedBlock = _poolBlocked.Has(player) == false;

                    if (viewing.AddedBlock)
                        _poolBlocked.Add(player);

                    ref var data = ref _poolPeephole.Get(peephole);
                    if (data.EnterSound != null && data.Camera != null)
                        _audio.PlayOn(data.EnterSound, data.Camera.transform);

                    return;
                }
            }
        }
    }
}
