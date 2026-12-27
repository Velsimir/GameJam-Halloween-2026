using UnityEngine;

namespace Game.Scripts.ECS.Components.Fear
{
    public struct SafeZone
    {
        public Bounds Area;
        public float DecayMultiplier;
    }
}
