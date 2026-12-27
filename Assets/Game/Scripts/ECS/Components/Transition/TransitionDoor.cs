using Game.Scripts.Configs.Audio;
using UnityEngine;

namespace Game.Scripts.ECS.Components.Transition
{
    public struct TransitionDoor
    {
        public Transform Target;
        public Transform BackTarget;
        public Transform Origin;
        public string GoPromptKey;
        public string EnterThoughtKey;
        public SoundDefinition OpenSound;
        public SoundDefinition CloseSound;
    }
}
