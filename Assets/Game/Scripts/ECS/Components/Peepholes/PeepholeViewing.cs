using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Components.Peepholes
{
    public struct PeepholeViewing
    {
        public EcsPackedEntity Peephole;
        public float Yaw;
        public float Pitch;
        public bool AddedBlock;
    }
}
