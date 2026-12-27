using Game.Scripts.Configs.Audio;
using UnityEngine;

namespace Game.Scripts.ECS.Components.Lighting
{
    public struct LightSwitch
    {
        public Light[] Lights;
        public Transform Point;
        public bool IsOn;
        public SoundDefinition ClickSound;
        public string OnPromptKey;
        public string OffPromptKey;
    }
}
