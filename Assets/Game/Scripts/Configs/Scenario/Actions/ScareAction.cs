using System;
using Game.Scripts.ECS.Components.Fear;
using Game.Scripts.Services.Scenario;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Scripts.Configs.Scenario.Actions
{
    [Serializable]
    public class ScareAction : ScenarioAction
    {
        [SerializeField, Range(0f, 1f)] private float _strength = 1f;
        [SerializeField, Tooltip("Три фазы: тишина → удар → хвост")] private bool _prepare;
        [SerializeField, Tooltip("Не учитывать кулдаун скримеров")] private bool _ignoreCooldown;

        public override void Execute(EcsWorld world, ScenarioContext context)
        {
            ref ScareRequest request = ref world.GetPool<ScareRequest>().Add(world.NewEntity());
            request.Strength = _strength;
            request.Prepare = _prepare;
            request.IgnoreBudget = _ignoreCooldown;
        }
    }
}
