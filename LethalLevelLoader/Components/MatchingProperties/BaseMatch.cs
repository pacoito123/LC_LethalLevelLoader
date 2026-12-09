using System;
using System.Collections.Generic;
using UnityEngine;
using static LethalLevelLoader.MatchingProperties;

namespace LethalLevelLoader
{
    [Serializable]
    public abstract class BaseMatch(MatchingStrategyType matchingStrategy, params IEnumerable<StringWithRarity> matchingStrings)
    {
        [field: HideInInspector][field: SerializeField] public string DisplayName { get; set; }

        [field: SerializeField] public MatchingStrategyType MatchingStrategy { get; set; } = matchingStrategy;
        [field: SerializeField] public List<StringWithRarity> MatchingStrings { get; set; } = [.. matchingStrings];

        [field: HideInInspector][field: SerializeField] public MatchingProperties ParentMatchingProperties { get; set; }

        public abstract void RefreshName();

        public void UpdateRarity(ref int currentValue, StringWithRarity matchedString)
        {
            DebugHelper.Log($"Found match '{matchedString.Name}' ({matchedString.Rarity}) in '{ParentMatchingProperties.name}': [{this}]", DebugType.Developer);
            currentValue = matchedString.Rarity;
        }
    }

    [Serializable]
    public abstract class BaseMatch<T, TEnum>(TEnum matchingType, MatchingStrategyType matchingStrategy, params IEnumerable<StringWithRarity> matchingStrings) : BaseMatch(matchingStrategy, matchingStrings) where T : ExtendedContent where TEnum : Enum
    {
        [field: SerializeField] public TEnum MatchingType { get; set; } = matchingType;

        public virtual bool TryMatch(T extendedContent, int currentValue, out int matchedRarity)
        {
            matchedRarity = currentValue;

            if (MatchingStrategy is MatchingStrategyType.LastMatch)
            {
                for (int i = MatchingStrings.Count - 1; i >= 0; i--)
                {
                    StringWithRarity matchingString = MatchingStrings[i];
                    if (matchingString == null || !IsMatch(extendedContent, matchingString)) continue;

                    UpdateRarity(ref matchedRarity, matchingString);
                    break;
                }
                return (currentValue != matchedRarity);
            }

            for (int i = 0; i < MatchingStrings.Count; i++)
            {
                StringWithRarity matchingString = MatchingStrings[i];
                if (matchingString == null || !IsMatch(extendedContent, matchingString)) continue;

                if (MatchingStrategy is MatchingStrategyType.FirstMatch
                    || (MatchingStrategy is MatchingStrategyType.LowestWeight && matchingString.Rarity == 0))
                {
                    UpdateRarity(ref matchedRarity, matchingString);
                    break;
                }
                if (matchingString.Rarity == matchedRarity) continue;
                if ((MatchingStrategy is MatchingStrategyType.HighestWeight && matchingString.Rarity > matchedRarity)
                    || (MatchingStrategy is MatchingStrategyType.LowestWeight && (matchingString.Rarity < matchedRarity || matchedRarity == -1)))
                {
                    UpdateRarity(ref matchedRarity, matchingString);
                }
            }
            return (currentValue != matchedRarity);
        }

        protected abstract bool IsMatch(T extendedContent, StringWithRarity matchingString);

        public override void RefreshName() => DisplayName = $"{MatchingType} ({MatchingStrings.Count} Match{((MatchingStrings.Count == 1) ? string.Empty : "es")})";
        public override string ToString() => $"{MatchingType} ({MatchingStrategy}): {string.Join(", ", MatchingStrings)}";
    }
}