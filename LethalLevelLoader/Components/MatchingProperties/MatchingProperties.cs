using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalLevelLoader
{
    public abstract class MatchingProperties : ScriptableObject, ISerializationCallbackReceiver
    {
        public enum MatchingStrategyType { HighestWeight, LowestWeight, FirstMatch, LastMatch };

        [field: Space(5)]
        [field: SerializeField] public MatchingStrategyType MatchingStrategy { get; set; }

        [Obsolete][HideInInspector] public List<StringWithRarity> modNames = new List<StringWithRarity>();
        [Obsolete][HideInInspector] public List<StringWithRarity> authorNames = new List<StringWithRarity>();

        public void OnBeforeSerialize() { }
        public abstract void OnAfterDeserialize();
    }

    public abstract class MatchingProperties<T> : MatchingProperties where T : BaseMatch
    {
        [field: Space(5)]
        [field: SerializeField] public List<T> Matches { get; set; } = [];

        public override void OnAfterDeserialize() => ConvertObsoleteValues(clearLists: Application.isEditor);

        private void OnValidate() => RefreshMatches();

        protected abstract void ConvertObsoleteValues(bool clearLists);

        protected void RefreshMatches()
        {
            foreach (T match in Matches)
            {
                if (match != null)
                {
                    match.ParentMatchingProperties = this;
                    match.RefreshName();
                }
            }
        }

        public void UpdateRarity(ref int currentValue, int newValue, Enum matchingType, MatchingStrategyType matchingStrategy)
        {
            string weightString = ((currentValue == -1) ? string.Empty : $"({currentValue}) -> ") + $"({newValue})";
            DebugHelper.Log($"{((currentValue == -1) ? "Setting" : "Updating")} weights for '{name}' ({MatchingStrategy}): {weightString} due to match: [{matchingType} ({matchingStrategy})]", DebugType.Developer);
            currentValue = newValue;
        }
    }
}
