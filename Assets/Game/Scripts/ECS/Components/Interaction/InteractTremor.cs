using Leopotam.EcsLite;

namespace Game.Scripts.ECS.Components.Interaction
{
    public struct InteractTremor
    {
        public EcsPackedEntity Target;
        public float Elapsed;
        public float Required;
    }
}
