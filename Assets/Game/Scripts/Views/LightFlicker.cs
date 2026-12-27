using UnityEngine;

namespace Game.Scripts.Views
{
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] private float _minFactor = 0.55f;
        [SerializeField] private float _maxFactor = 1f;
        [SerializeField] private float _speed = 6f;
        [SerializeField, Range(0f, 1f)] private float _dropoutChance = 0.02f;
        [SerializeField] private float _dropoutDuration = 0.08f;
        [SerializeField, Tooltip("Мигает только рядом с активной аномалией (включает AnomalyLightFlickerSystem)")] private bool _anomalyReactive;

        private Light _light;
        private float _baseIntensity;
        private float _seed;
        private float _dropoutUntil;
        private float _speedScale = 1f;
        private float _depthScale = 1f;
        private float _dropoutScale = 1f;

        public bool AnomalyReactive => _anomalyReactive;

        public void SetTension(float speedScale, float depthScale, float dropoutScale)
        {
            _speedScale = Mathf.Max(0f, speedScale);
            _depthScale = Mathf.Max(0f, depthScale);
            _dropoutScale = Mathf.Max(0f, dropoutScale);
        }

        private void Awake()
        {
            _light = GetComponent<Light>();
            _baseIntensity = _light.intensity;
            _seed = Random.value * 100f;
        }

        private void OnDisable()
        {
            if (_light != null)
                _light.intensity = _baseIntensity;
            _dropoutUntil = 0f;
        }

        private void Update()
        {
            if (Time.time < _dropoutUntil)
            {
                _light.intensity = 0f;
                return;
            }

            if (Random.value < Mathf.Clamp01(_dropoutChance * _dropoutScale) * Time.deltaTime * 60f)
                _dropoutUntil = Time.time + _dropoutDuration;

            float noise = Mathf.PerlinNoise(_seed, Time.time * _speed * _speedScale);
            float minFactor = Mathf.Clamp(_maxFactor - (_maxFactor - _minFactor) * _depthScale, 0f, _maxFactor);
            _light.intensity = _baseIntensity * Mathf.Lerp(minFactor, _maxFactor, noise);
        }
    }
}
