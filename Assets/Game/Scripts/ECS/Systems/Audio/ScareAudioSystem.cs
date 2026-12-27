using Game.Scripts.Configs;
using Game.Scripts.Configs.Audio;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.ECS.Components.Player;
using Game.Scripts.Services.Audio;
using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Systems.Audio
{
    public class ScareAudioSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private readonly AudioConfig _audioConfig;
        private readonly FearConfig _fearConfig;
        private readonly IAudioService _audio;

        private EcsFilter _filter;
        private EcsPool<ScarePhaseChanged> _poolChanged;
        private EcsPool<ScareAudio> _poolAudio;

        public ScareAudioSystem(AudioConfig audioConfig, FearConfig fearConfig, IAudioService audio)
        {
            _audioConfig = audioConfig;
            _fearConfig = fearConfig;
            _audio = audio;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<PlayerTag>().Inc<ScarePhaseChanged>().End();
            _poolChanged = world.GetPool<ScarePhaseChanged>();
            _poolAudio = world.GetPool<ScareAudio>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int player in _filter)
            {
                if (_poolAudio.Has(player) == false)
                    _poolAudio.Add(player);

                ref ScareAudio scareAudio = ref _poolAudio.Get(player);

                switch (_poolChanged.Get(player).Cue)
                {
                    case ScareCue.SilenceStarted:
                        _audio.TransitionTo(_audioConfig.ScareSilenceSnapshot, _fearConfig.SilenceTransition);
                        break;
                    case ScareCue.Struck:
                        _audio.Play(_audioConfig.ScareSting);
                        scareAudio.Heartbeat.Stop(0f);
                        scareAudio.Heartbeat = _audio.Play(_audioConfig.ScareHeartbeat);
                        _audio.TransitionTo(_audioConfig.ScareTailSnapshot, _fearConfig.TailTransition);
                        break;
                    case ScareCue.Ended:
                        scareAudio.Heartbeat.Stop();
                        _audio.TransitionTo(_audioConfig.NormalSnapshot, _fearConfig.ReturnTransition);
                        break;
                }
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            _audio.TransitionTo(_audioConfig.NormalSnapshot, 0f);
        }
    }
}
