using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(fileName = "PeepholeConfig", menuName = "Configs/PeepholeConfig")]
    public class PeepholeConfig : ScriptableObject
    {
        [Header("Camera")]
        [SerializeField, Range(30f, 150f)] private float _fieldOfView = 100f;
        [SerializeField, Range(0f, 60f)] private float _maxYaw = 18f;
        [SerializeField, Range(0f, 45f)] private float _maxPitch = 10f;
        [SerializeField, Min(0f)] private float _sensitivityX = 0.05f;
        [SerializeField, Min(0f)] private float _sensitivityY = 0.05f;

        [Header("Lens")]
        [SerializeField, Range(-1f, 1f)] private float _distortion = 0.6f;
        [SerializeField, Range(0.01f, 5f)] private float _distortionScale = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _vignetteIntensity = 0.55f;
        [SerializeField, Range(0.01f, 1f)] private float _vignetteSmoothness = 0.35f;

        public float FieldOfView => _fieldOfView;
        public float MaxYaw => _maxYaw;
        public float MaxPitch => _maxPitch;
        public float SensitivityX => _sensitivityX;
        public float SensitivityY => _sensitivityY;
        public float Distortion => _distortion;
        public float DistortionScale => _distortionScale;
        public float VignetteIntensity => _vignetteIntensity;
        public float VignetteSmoothness => _vignetteSmoothness;
    }
}
