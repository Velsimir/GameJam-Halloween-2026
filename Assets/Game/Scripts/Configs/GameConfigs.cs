using Game.Scripts.Configs.Audio;
using Game.Scripts.Configs.Scenario;
using Game.Scripts.ECS.Authoring;
using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfigs")]
    public class GameConfigs : ScriptableObject
    {
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private WalkConfig _walkConfig;
        [SerializeField] private GravityConfig _gravityConfigs;
        [SerializeField] private FearConfig _fearConfig;
        [SerializeField] private InteractionPromptConfig _interactionPromptConfig;

        [SerializeField] private ScreenFadeConfig _screenFadeConfig;
        [SerializeField] private ObjectiveConfig _objectiveConfig;

        [SerializeField] private ScenarioConfig _scenarioConfig;
        [SerializeField] private DayScenario[] _dayScenarios;
        [SerializeField] private DayFlowConfig _dayFlowConfig;

        [SerializeField] private AudioConfig _audioConfig;

        [SerializeField] private DoorConfig _doorConfig;
        [SerializeField] private PeepholeConfig _peepholeConfig;
        [SerializeField] private AtmosphereConfig _atmosphereConfig;

        public DayFlowConfig DayFlowConfig => _dayFlowConfig;
        public AudioConfig AudioConfig => _audioConfig;
        public DoorConfig DoorConfig => _doorConfig;
        public PeepholeConfig PeepholeConfig => _peepholeConfig;
        public AtmosphereConfig AtmosphereConfig => _atmosphereConfig;

        public DayScenario FindNextDayScenario(int day)
        {
            if (_dayScenarios == null) return null;

            for (int i = 0; i < _dayScenarios.Length - 1; i++)
            {
                if (_dayScenarios[i] != null && _dayScenarios[i].Day == day)
                    return _dayScenarios[i + 1];
            }

            return null;
        }

        public ObjectiveConfig ObjectiveConfig => _objectiveConfig;
        public ScenarioConfig ScenarioConfig => _scenarioConfig;
        public ScreenFadeConfig ScreenFadeConfig => _screenFadeConfig;
        public PlayerConfig PlayerConfig => _playerConfig;
        public WalkConfig WalkConfig => _walkConfig;
        public GravityConfig GravityConfig => _gravityConfigs;
        public FearConfig FearConfig => _fearConfig;
        public InteractionPromptConfig InteractionPromptConfig => _interactionPromptConfig;

        public DayScenario FindDayScenario(int day)
        {
            if (_dayScenarios == null) return null;

            foreach (DayScenario scenario in _dayScenarios)
            {
                if (scenario != null && scenario.Day == day)
                    return scenario;
            }

            return null;
        }
    }
}