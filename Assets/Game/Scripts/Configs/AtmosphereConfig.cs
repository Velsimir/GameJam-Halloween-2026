using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(fileName = "AtmosphereConfig", menuName = "Configs/AtmosphereConfig")]
    public class AtmosphereConfig : ScriptableObject
    {
        [Header("Day tension 0 → 1")]
        [SerializeField, Range(0f, 1f), Tooltip("Базовый вес VHS_Heavy (VhsBoost) при напряжённости 0 и 1")] private float _vhsWeightAt0;
        [SerializeField, Range(0f, 1f)] private float _vhsWeightAt1 = 0.45f;
        [SerializeField, Min(0f), Tooltip("Множитель скорости мигания LightFlicker")] private float _flickerSpeedAt0 = 0.6f;
        [SerializeField, Min(0f)] private float _flickerSpeedAt1 = 2f;
        [SerializeField, Min(0f), Tooltip("Множитель глубины мигания (1 − MinFactor)")] private float _flickerDepthAt0 = 0.5f;
        [SerializeField, Min(0f)] private float _flickerDepthAt1 = 1.6f;
        [SerializeField, Min(0f), Tooltip("Множитель шанса провала света")] private float _flickerDropoutAt0 = 0.3f;
        [SerializeField, Min(0f)] private float _flickerDropoutAt1 = 3f;
        [SerializeField, Min(0.05f), Tooltip("Множитель интервала AmbientEmitter (меньше = чаще)")] private float _ambientIntervalAt0 = 1.5f;
        [SerializeField, Min(0.05f)] private float _ambientIntervalAt1 = 0.5f;
        [SerializeField, Min(0f), Tooltip("Множитель шанса лишнего шага эха")] private float _echoChanceAt0 = 0.5f;
        [SerializeField, Min(0f)] private float _echoChanceAt1 = 2f;

        [Header("Anomaly lights")]
        [SerializeField, Min(0f), Tooltip("Лампа с AnomalyReactive мигает, если активная аномалия ближе")] private float _anomalyFlickerRadius = 4.5f;
        [SerializeField, Min(0.02f)] private float _anomalyFlickerCheckInterval = 0.25f;

        public float VhsWeight(float tension) => Mathf.Lerp(_vhsWeightAt0, _vhsWeightAt1, tension);
        public float FlickerSpeed(float tension) => Mathf.Lerp(_flickerSpeedAt0, _flickerSpeedAt1, tension);
        public float FlickerDepth(float tension) => Mathf.Lerp(_flickerDepthAt0, _flickerDepthAt1, tension);
        public float FlickerDropout(float tension) => Mathf.Lerp(_flickerDropoutAt0, _flickerDropoutAt1, tension);
        public float AmbientIntervalScale(float tension) => Mathf.Max(0.05f, Mathf.Lerp(_ambientIntervalAt0, _ambientIntervalAt1, tension));
        public float EchoChanceScale(float tension) => Mathf.Lerp(_echoChanceAt0, _echoChanceAt1, tension);
        public float AnomalyFlickerRadius => _anomalyFlickerRadius;
        public float AnomalyFlickerCheckInterval => _anomalyFlickerCheckInterval;
    }
}
