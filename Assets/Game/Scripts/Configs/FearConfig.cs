using UnityEngine;

namespace Game.Scripts.Configs
{
    public enum ScareCooldownMode
    {
        FalseAlarm,
        Drop
    }

    [CreateAssetMenu(fileName = "FearConfig", menuName = "Configs/FearConfig")]
    public class FearConfig : ScriptableObject
    {
        [Header("Fear factor")]
        [SerializeField] private float _growthSpeed = 0.6f;
        [SerializeField] private float _decaySpeed = 0.25f;
        [SerializeField] private float _maxValue = 1f;

        [Header("Scare")]
        [SerializeField] private float _scareFearBoost = 0.6f;
        [SerializeField] private float _scareDuration = 0.7f;
        [SerializeField] private float _scarePositionAmplitude = 0.08f;
        [SerializeField] private float _scareRotationAmplitude = 4f;
        [SerializeField] private float _scareFovAmplitude = 12f;
        [SerializeField] private float _scareFrequency = 28f;

        [Header("Scare phases")]
        [SerializeField, Min(0f)] private float _silenceDuration = 1.5f;
        [SerializeField, Min(0f)] private float _silenceTransition = 0.25f;
        [SerializeField, Min(0f)] private float _tailDuration = 3f;
        [SerializeField, Min(0f)] private float _tailTransition = 0.4f;
        [SerializeField, Min(0f)] private float _returnTransition = 1.5f;

        [Header("Scare budget")]
        [SerializeField, Min(0f), Tooltip("Секунды между настоящими скримерами; 0 = без кулдауна")] private float _scareCooldown = 45f;
        [SerializeField] private ScareCooldownMode _cooldownMode = ScareCooldownMode.FalseAlarm;
        [SerializeField, Range(5f, 90f)] private float _falseAlarmConeAngle = 70f;
        [SerializeField, Min(0.5f)] private float _falseAlarmDistanceMin = 2.5f;
        [SerializeField, Min(0.5f)] private float _falseAlarmDistanceMax = 4.5f;
        [SerializeField, Range(0f, 1f)] private float _falseAlarmVolume = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _falseAlarmVerticalScale = 0.3f;

        [Header("Consequences: look lag")]
        [SerializeField, Range(0f, 1f)] private float _lookLagThreshold = 0.4f;
        [SerializeField, Min(0f), Tooltip("Секунды запаздывания взгляда при страхе 1")] private float _lookLagMax = 0.16f;
        [SerializeField] private AnimationCurve _lookLagCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [Header("Consequences: move speed")]
        [SerializeField, Range(0f, 1f)] private float _moveSlowThreshold = 0.5f;
        [SerializeField, Range(0.1f, 1f), Tooltip("Множитель скорости при страхе 1")] private float _moveSpeedAtMax = 0.65f;
        [SerializeField] private AnimationCurve _moveSlowCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [Header("Consequences: shaking hands (hold E)")]
        [SerializeField, Range(0f, 1f)] private float _tremorThreshold = 0.55f;
        [SerializeField, Min(0f), Tooltip("Секунды удержания E на пороге")] private float _tremorHoldMin = 0.35f;
        [SerializeField, Min(0f), Tooltip("Секунды удержания E при страхе 1")] private float _tremorHoldMax = 1.2f;
        [SerializeField] private AnimationCurve _tremorCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [Header("Consequences: fear thoughts")]
        [SerializeField, Range(0f, 1f), Tooltip("Выше этого страха мысль с ключом K заменяется на K + суффикс, если такой ключ есть")] private float _fearThoughtThreshold = 0.6f;
        [SerializeField] private string _fearThoughtSuffix = "_fear";

        [Header("Illumination estimate")]
        [SerializeField, Min(0f), Tooltip("Добавка к освещённости от неба/окружения")] private float _ambientIllumination = 0f;
        [SerializeField, Range(0f, 1f), Tooltip("Доля света лампы, если между лампой и головой стена")] private float _occludedLightFactor = 0.08f;
        [SerializeField, Min(0f)] private float _directionalWeight = 0.2f;
        [SerializeField, Min(0.1f)] private float _lightCacheRefresh = 2f;
        [SerializeField, Min(0f), Tooltip("Ниже — темнота начинает пугать")] private float _darkThreshold = 0.12f;
        [SerializeField, Min(0f), Tooltip("Ниже — полная темнота")] private float _darkFull = 0.03f;
        [SerializeField, Min(0f), Tooltip("Выше — светло, страх спадает быстрее")] private float _litThreshold = 0.6f;

        [Header("Fear sources (weights add up, clamp to 1)")]
        [SerializeField, Range(0f, 1f)] private float _darknessWeight = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _anomalyGazeWeight = 0.45f;
        [SerializeField, Min(0.1f), Tooltip("Секунды взгляда до полного вклада")] private float _anomalyGazeRamp = 3f;
        [SerializeField, Min(0f), Tooltip("Скорость спада счётчика взгляда, сек/сек")] private float _anomalyGazeDecay = 1.5f;
        [SerializeField, Range(5f, 90f), Tooltip("Половина угла «в кадре»")] private float _anomalyGazeAngle = 30f;
        [SerializeField, Range(0f, 1f)] private float _exposedBackWeight = 0.3f;
        [SerializeField, Min(0f), Tooltip("Секунды спиной к открытому проёму в темноте до начала страха")] private float _exposedBackDelay = 4f;
        [SerializeField, Min(0.1f)] private float _exposedBackRamp = 3f;
        [SerializeField, Min(0.5f)] private float _exposedBackDistance = 4f;
        [SerializeField, Range(10f, 90f), Tooltip("Половина конуса за спиной")] private float _exposedBackConeAngle = 60f;
        [SerializeField, Min(0f), Tooltip("Темнота для спины: освещённость ниже этого")] private float _exposedBackMaxIllumination = 0.2f;

        [Header("Recovery (decay multipliers)")]
        [SerializeField, Min(1f)] private float _litDecayMultiplier = 1.8f;
        [SerializeField, Min(1f)] private float _bedDecayMultiplier = 3f;

        [Header("Post process")]
        [SerializeField] private float _vignetteMax = 0.5f;
        [SerializeField] private float _vignetteSmoothness = 0.5f;
        [SerializeField] private float _filmGrainMax = 0.6f;
        [SerializeField] private float _chromaticAberrationMax = 0.7f;
        [SerializeField] private float _postProcessResponse = 4f;

        public float GrowthSpeed => _growthSpeed;
        public float DecaySpeed => _decaySpeed;
        public float MaxValue => _maxValue;
        public float ScareFearBoost => _scareFearBoost;
        public float ScareDuration => _scareDuration;
        public float ScarePositionAmplitude => _scarePositionAmplitude;
        public float ScareRotationAmplitude => _scareRotationAmplitude;
        public float ScareFovAmplitude => _scareFovAmplitude;
        public float ScareFrequency => _scareFrequency;
        public float SilenceDuration => _silenceDuration;
        public float SilenceTransition => _silenceTransition;
        public float TailDuration => _tailDuration;
        public float TailTransition => _tailTransition;
        public float ReturnTransition => _returnTransition;
        public float ScareCooldown => _scareCooldown;
        public ScareCooldownMode CooldownMode => _cooldownMode;
        public float FalseAlarmConeAngle => _falseAlarmConeAngle;
        public float FalseAlarmDistanceMin => Mathf.Min(_falseAlarmDistanceMin, _falseAlarmDistanceMax);
        public float FalseAlarmDistanceMax => Mathf.Max(_falseAlarmDistanceMin, _falseAlarmDistanceMax);
        public float FalseAlarmVolume => _falseAlarmVolume;
        public float FalseAlarmVerticalScale => _falseAlarmVerticalScale;
        public float VignetteMax => _vignetteMax;
        public float VignetteSmoothness => _vignetteSmoothness;
        public float FilmGrainMax => _filmGrainMax;
        public float ChromaticAberrationMax => _chromaticAberrationMax;
        public float PostProcessResponse => _postProcessResponse;

        public float LookLagThreshold => _lookLagThreshold;
        public float LookLagMax => _lookLagMax;
        public AnimationCurve LookLagCurve => _lookLagCurve;
        public float MoveSlowThreshold => _moveSlowThreshold;
        public float MoveSpeedAtMax => _moveSpeedAtMax;
        public AnimationCurve MoveSlowCurve => _moveSlowCurve;
        public float TremorThreshold => _tremorThreshold;
        public float TremorHoldMin => _tremorHoldMin;
        public float TremorHoldMax => _tremorHoldMax;
        public AnimationCurve TremorCurve => _tremorCurve;
        public float FearThoughtThreshold => _fearThoughtThreshold;
        public string FearThoughtSuffix => _fearThoughtSuffix;
        public float AmbientIllumination => _ambientIllumination;
        public float OccludedLightFactor => _occludedLightFactor;
        public float DirectionalWeight => _directionalWeight;
        public float LightCacheRefresh => _lightCacheRefresh;
        public float DarkThreshold => Mathf.Max(_darkThreshold, _darkFull + 0.001f);
        public float DarkFull => _darkFull;
        public float LitThreshold => _litThreshold;
        public float DarknessWeight => _darknessWeight;
        public float AnomalyGazeWeight => _anomalyGazeWeight;
        public float AnomalyGazeRamp => _anomalyGazeRamp;
        public float AnomalyGazeDecay => _anomalyGazeDecay;
        public float AnomalyGazeAngle => _anomalyGazeAngle;
        public float ExposedBackWeight => _exposedBackWeight;
        public float ExposedBackDelay => _exposedBackDelay;
        public float ExposedBackRamp => _exposedBackRamp;
        public float ExposedBackDistance => _exposedBackDistance;
        public float ExposedBackConeAngle => _exposedBackConeAngle;
        public float ExposedBackMaxIllumination => _exposedBackMaxIllumination;
        public float LitDecayMultiplier => _litDecayMultiplier;
        public float BedDecayMultiplier => _bedDecayMultiplier;

        public static float EvaluateAbove(float value, float threshold, AnimationCurve curve)
        {
            if (value <= threshold) return 0f;
            float t = threshold >= 1f ? 1f : Mathf.Clamp01((value - threshold) / (1f - threshold));
            return curve != null && curve.length > 0 ? Mathf.Clamp01(curve.Evaluate(t)) : t;
        }
    }
}
