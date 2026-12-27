using Game.Scripts.ECS.Components.Interaction;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Views;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Interaction
{
    public class InteractHoldIndicatorSystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly InteractionPromptView _view;

        private EcsFilter _playerFilter;
        private EcsPool<InteractTremor> _tremorPool;
        private float _shown = -1f;

        public InteractHoldIndicatorSystem(InteractionPromptView view)
        {
            _view = view;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _playerFilter = world.Filter<PlayerTag>().End();
            _tremorPool = world.GetPool<InteractTremor>();
        }

        public void Run(IEcsSystems systems)
        {
            float progress = 0f;
            foreach (int player in _playerFilter)
            {
                if (_tremorPool.Has(player))
                {
                    InteractTremor tremor = _tremorPool.Get(player);
                    progress = tremor.Required > 0f ? tremor.Elapsed / tremor.Required : 1f;
                    if (progress <= 0f) progress = 0.001f;
                }

                break;
            }

            if (progress == _shown)
                return;

            _shown = progress;
            _view.SetHoldProgress(progress);
        }
    }
}
