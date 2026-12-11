using System;
using System.Collections.Generic;
using static LethalLevelLoader.LevelMatch;

namespace LethalLevelLoader
{
    [Serializable]
    public class LevelMatch(LevelMatchingType matchingType, MatchingProperties.MatchingStrategyType matchingStrategy, params IEnumerable<StringWithRarity> matchingStrings) : BaseMatch<ExtendedLevel, LevelMatchingType>(matchingType, matchingStrategy, matchingStrings)
    {
        [Serializable]
        public enum LevelMatchingType { ModNames, AuthorNames, LevelTags, CurrentRoutePrice, CurrentWeather, PlanetNames };

        protected override bool IsMatch(ExtendedLevel extendedLevel, StringWithRarity matchingString) => !string.IsNullOrEmpty(matchingString?.Name) && ((MatchingType) switch
        {
            LevelMatchingType.ModNames => (matchingString.Name.EqualsSanitized(extendedLevel.ModName)),
            LevelMatchingType.AuthorNames => (matchingString.Name.EqualsSanitized(extendedLevel.AuthorName)),
            LevelMatchingType.LevelTags => (extendedLevel.ContentTags.FindIndex(levelTag => matchingString.Name.EqualsSanitized($"{levelTag}")) != -1),
            LevelMatchingType.CurrentRoutePrice => (matchingString.EvaluateRange(extendedLevel.RoutePrice)),
            LevelMatchingType.CurrentWeather => (matchingString.Name.EqualsSanitized($"{extendedLevel.SelectableLevel.currentWeather}")),
            LevelMatchingType.PlanetNames => (matchingString.Name.EqualsSanitized($"{extendedLevel.NumberlessPlanetName}") || matchingString.Name.EqualsSanitized($"{extendedLevel.SelectableLevel.PlanetName}")),
            _ => (false),
        });
    }
}