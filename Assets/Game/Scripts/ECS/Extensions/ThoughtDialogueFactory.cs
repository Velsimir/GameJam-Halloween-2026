using System.Collections.Generic;
using UnityEngine;
using Velsi.Typecraft.Dialogue;
using Velsi.Typecraft.Text;

namespace Game.Scripts.ECS.Extensions
{
    public static class ThoughtDialogueFactory
    {
        private const string Table = "Main";
        private const float HoldSeconds = 3f;

        private static readonly Dictionary<string, DialogueAsset> Cache = new Dictionary<string, DialogueAsset>();
        private static readonly Dictionary<DialogueAsset, string> Keys = new Dictionary<DialogueAsset, string>();
        private static readonly Dictionary<string, bool> Existing = new Dictionary<string, bool>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache()
        {
            Cache.Clear();
            Keys.Clear();
            Existing.Clear();
        }

        public static bool TryGetKey(DialogueAsset asset, out string key)
        {
            key = null;
            return asset != null && Keys.TryGetValue(asset, out key);
        }

        public static bool HasKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            if (Existing.TryGetValue(key, out bool known)) return known;

            bool found = false;
            ITextSource source = Velsi.Typecraft.Typecraft.Settings != null ? Velsi.Typecraft.Typecraft.Settings.TextSource : null;
            source?.Request(Table, key, source.BaseLocale, entry => found = entry.Found);

            Existing[key] = found;
            return found;
        }

        public static DialogueAsset Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (Cache.TryGetValue(key, out DialogueAsset cached) && cached != null) return cached;

            DialogueAsset asset = ScriptableObject.CreateInstance<DialogueAsset>();
            asset.hideFlags = HideFlags.HideAndDontSave;
            asset.DefaultTable = Table;

            StartNode start = asset.AddNode(new StartNode());
            LineNode line = asset.AddNode(new LineNode { Key = key, Advance = LineAdvance.AfterText, Seconds = HoldSeconds });
            EndNode end = asset.AddNode(new EndNode());
            start.Next = line.Id;
            line.Next = end.Id;

            Cache[key] = asset;
            Keys[asset] = key;
            return asset;
        }
    }
}
