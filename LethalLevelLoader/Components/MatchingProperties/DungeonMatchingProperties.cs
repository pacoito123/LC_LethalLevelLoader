using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalLevelLoader
{
    [CreateAssetMenu(fileName = "DungeonMatchingProperties", menuName = "Lethal Level Loader/Utility/DungeonMatchingProperties", order = 13)]
    public class DungeonMatchingProperties : MatchingProperties<DungeonMatch>
    {
        [Obsolete][HideInInspector] public List<StringWithRarity> dungeonTags = new List<StringWithRarity>();
        [Obsolete][HideInInspector] public List<StringWithRarity> dungeonNames = new List<StringWithRarity>();

        public static DungeonMatchingProperties Create(ExtendedContent extendedContent)
        {
            DungeonMatchingProperties dungeonMatchingProperties = CreateInstance<DungeonMatchingProperties>();
            dungeonMatchingProperties.name = extendedContent.name + "DungeonMatchingProperties";
            return (dungeonMatchingProperties);
        }

        public int GetDynamicRarity(ExtendedDungeonFlow extendedDungeonFlow)
        {
            int returnRarity = -1;

            if (MatchingStrategy is MatchingStrategyType.LastMatch)
            {
                for (int i = Matches.Count - 1; i >= 0; i--)
                {
                    DungeonMatch dungeonMatch = Matches[i];
                    if (dungeonMatch?.TryMatch(extendedDungeonFlow, returnRarity, out int matchedRarity) == true)
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, dungeonMatch.MatchingType, dungeonMatch.MatchingStrategy);
                        break;
                    }
                }
                return (returnRarity);
            }

            for (int i = 0; i < Matches.Count; i++)
            {
                DungeonMatch dungeonMatch = Matches[i];
                if (dungeonMatch?.TryMatch(extendedDungeonFlow, returnRarity, out int matchedRarity) == true)
                {
                    if (MatchingStrategy is MatchingStrategyType.FirstMatch
                        || (MatchingStrategy is MatchingStrategyType.LowestWeight && matchedRarity == 0))
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, dungeonMatch.MatchingType, dungeonMatch.MatchingStrategy);
                        break;
                    }
                    if (matchedRarity == returnRarity) continue;
                    if ((MatchingStrategy is MatchingStrategyType.HighestWeight && matchedRarity > returnRarity)
                        || (MatchingStrategy is MatchingStrategyType.LowestWeight && (matchedRarity < returnRarity || returnRarity == -1)))
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, dungeonMatch.MatchingType, dungeonMatch.MatchingStrategy);
                    }
                }
            }
            return ((returnRarity > 0) ? returnRarity : 0);
        }

        public void ApplyValues(List<StringWithRarity> newModNames = null, List<StringWithRarity> newAuthorNames = null, List<StringWithRarity> newDungeonTags = null, List<StringWithRarity> newDungeonNames = null)
        {
            Matches.Clear();

            if (newModNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.ModNames, default, newModNames));
            if (newAuthorNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.AuthorNames, default, newAuthorNames));
            if (newDungeonNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.DungeonNames, default, newDungeonNames));

            RefreshMatches();
        }

        protected override void ConvertObsoleteValues(bool clearLists = false)
        {
            if (modNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.ModNames, default, modNames));
            if (authorNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.AuthorNames, default, authorNames));
            if (dungeonNames.Count > 0)
                Matches.Add(new(DungeonMatch.DungeonMatchingType.DungeonNames, default, dungeonNames));

            if (clearLists)
            {
                modNames.Clear();
                authorNames.Clear();
                dungeonNames.Clear();
            }

            RefreshMatches();
        }
    }
}
