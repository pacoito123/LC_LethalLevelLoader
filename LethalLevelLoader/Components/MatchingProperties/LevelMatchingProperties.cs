using System;
using System.Collections.Generic;
using UnityEngine;

namespace LethalLevelLoader
{
    [CreateAssetMenu(fileName = "LevelMatchingProperties", menuName = "Lethal Level Loader/Utility/LevelMatchingProperties", order = 12)]
    public class LevelMatchingProperties : MatchingProperties<LevelMatch>
    {
        [Obsolete][HideInInspector] public List<StringWithRarity> levelTags = new List<StringWithRarity>();
        [Obsolete][HideInInspector] public List<Vector2WithRarity> currentRoutePrice = new List<Vector2WithRarity>();
        [Obsolete][HideInInspector] public List<StringWithRarity> currentWeather = new List<StringWithRarity>();
        [Obsolete][HideInInspector] public List<StringWithRarity> planetNames = new List<StringWithRarity>();

        public static LevelMatchingProperties Create(ExtendedContent extendedContent)
        {
            LevelMatchingProperties levelMatchingProperties = CreateInstance<LevelMatchingProperties>();
            levelMatchingProperties.name = extendedContent.name + "LevelMatchingProperties";
            return (levelMatchingProperties);
        }

        public int GetDynamicRarity(ExtendedLevel extendedLevel)
        {
            int returnRarity = -1;

            if (MatchingStrategy is MatchingStrategyType.LastMatch)
            {
                for (int i = Matches.Count - 1; i >= 0; i--)
                {
                    LevelMatch levelMatch = Matches[i];
                    if (levelMatch?.TryMatch(extendedLevel, returnRarity, out int matchedRarity) == true)
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, levelMatch.MatchingType, levelMatch.MatchingStrategy);
                        break;
                    }
                }
                return (returnRarity);
            }

            for (int i = 0; i < Matches.Count; i++)
            {
                LevelMatch levelMatch = Matches[i];
                if (levelMatch?.TryMatch(extendedLevel, returnRarity, out int matchedRarity) == true)
                {
                    if (MatchingStrategy is MatchingStrategyType.FirstMatch
                        || (MatchingStrategy is MatchingStrategyType.LowestWeight && matchedRarity == 0))
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, levelMatch.MatchingType, levelMatch.MatchingStrategy);
                        break;
                    }
                    if (matchedRarity == returnRarity) continue;
                    if ((MatchingStrategy is MatchingStrategyType.HighestWeight && matchedRarity > returnRarity)
                        || (MatchingStrategy is MatchingStrategyType.LowestWeight && (matchedRarity < returnRarity || returnRarity == -1)))
                    {
                        UpdateRarity(ref returnRarity, matchedRarity, levelMatch.MatchingType, levelMatch.MatchingStrategy);
                    }
                }
            }
            return ((returnRarity > 0) ? returnRarity : 0);
        }

        public void ApplyValues(List<StringWithRarity> newModNames = null, List<StringWithRarity> newAuthorNames = null, List<StringWithRarity> newLevelTags = null, List<Vector2WithRarity> newRoutePrices = null, List<StringWithRarity> newCurrentWeathers = null, List<StringWithRarity> newPlanetNames = null)
        {
            Matches.Clear();

            if (newModNames?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.ModNames, default, newModNames));
            if (newAuthorNames?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.AuthorNames, default, newAuthorNames));
            if (newLevelTags?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.LevelTags, default, newLevelTags));
            /* if (newRoutePrices?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.CurrentRoutePrice, default, newRoutePrices)); */
            if (newCurrentWeathers?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.CurrentWeather, default, newCurrentWeathers));
            if (newPlanetNames?.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.PlanetNames, default, newPlanetNames));

            RefreshMatches();
        }

        protected override void ConvertObsoleteValues(bool clearLists = false)
        {
            if (modNames.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.ModNames, default, modNames));
            if (authorNames.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.AuthorNames, default, authorNames));
            if (levelTags.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.LevelTags, default, levelTags));
            /* if (currentRoutePrice.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.CurrentRoutePrice, default, currentRoutePrice)); */
            if (currentWeather.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.CurrentWeather, default, currentWeather));
            if (planetNames.Count > 0)
                Matches.Add(new(LevelMatch.LevelMatchingType.PlanetNames, default, planetNames));

            if (clearLists)
            {
                modNames.Clear();
                authorNames.Clear();
                levelTags.Clear();
                // currentRoutePrice.Clear();
                currentWeather.Clear();
                planetNames.Clear();
            }

            RefreshMatches();
        }
    }
}
