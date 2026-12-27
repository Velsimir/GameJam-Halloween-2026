using UnityEngine;

namespace Game.Scripts.Configs
{
    [CreateAssetMenu(fileName = "DoorConfig", menuName = "Configs/DoorConfig")]
    public class DoorConfig : ScriptableObject
    {
        [SerializeField, Min(0.05f), Tooltip("Сколько держать E, чтобы дверь начала приоткрываться вместо открыть/закрыть")]
        private float _holdThreshold = 0.3f;
        [SerializeField, Min(1f), Tooltip("Скорость приоткрывания при удержании, град/с")]
        private float _creepSpeed = 18f;

        public float HoldThreshold => _holdThreshold;
        public float CreepSpeed => _creepSpeed;
    }
}
