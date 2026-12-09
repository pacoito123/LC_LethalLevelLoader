using System;
using System.Collections.Generic;
using static LethalLevelLoader.MatchingProperties;
using static LethalLevelLoader.DungeonMatch;

namespace LethalLevelLoader
{
    [Serializable]
    public class DungeonMatch(DungeonMatchingType matchingType, MatchingStrategyType matchingStrategy, params IEnumerable<StringWithRarity> matchingStrings) : BaseMatch<ExtendedDungeonFlow, DungeonMatchingType>(matchingType, matchingStrategy, matchingStrings)
    {
        [Serializable]
        public enum DungeonMatchingType { ModNames, AuthorNames, DungeonTags, DungeonNames };

        protected override bool IsMatch(ExtendedDungeonFlow extendedDungeonFlow, StringWithRarity matchingString) => !string.IsNullOrEmpty(matchingString?.Name) && ((MatchingType) switch
        {
            DungeonMatchingType.ModNames => (matchingString.Name.EqualsSanitized(extendedDungeonFlow.ModName)),
            DungeonMatchingType.AuthorNames => (matchingString.Name.EqualsSanitized(extendedDungeonFlow.AuthorName)),
            DungeonMatchingType.DungeonTags => (extendedDungeonFlow.ContentTags.FindIndex(dungeonTag => matchingString.Name.EqualsSanitized($"{dungeonTag}")) != -1),
            DungeonMatchingType.DungeonNames => (matchingString.Name.EqualsSanitized($"{extendedDungeonFlow.DungeonName}") || matchingString.Name.EqualsSanitized($"{extendedDungeonFlow.name}")),
            _ => (false),
        });
    }
}