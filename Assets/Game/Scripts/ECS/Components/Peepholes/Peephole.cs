using Game.Scripts.Configs.Audio;
using UnityEngine;

namespace Game.Scripts.ECS.Components.Peepholes
{
    public struct Peephole
    {
        public UnityEngine.Camera Camera;
        public Quaternion BaseRotation;
        public SoundDefinition EnterSound;
    }
}
