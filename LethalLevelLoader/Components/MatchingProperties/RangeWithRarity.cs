using System;
using System.Globalization;

namespace LethalLevelLoader
{
    public partial class StringWithRarity
    {
        public bool EvaluateRange<T>(T value) where T : IComparable<T>, IConvertible // TODO: Might be worth caching?
        {
            if (string.IsNullOrEmpty(Name))
            {
                DebugHelper.LogWarning("Attempted to evaluate range with empty matching string. Skipping...", DebugType.Developer);
                return (false);
            }

            // Range format used by 'loaforcsSoundAPI', stolen because I'm evil!
            string[] parts = Name.Split("..", StringSplitOptions.None);
            switch (parts.Length)
            {
                case 1:
                    // Case when there's only one number in the condition.
                    return (TryConvert(parts[0], out T target) && target.CompareTo(value) == 0);
                case 2:
                    // Case when there's a range specified.
                    if (!TryConvert(parts[0], out T min) || !TryConvert(parts[1], out T max))
                    {
                        DebugHelper.LogWarning($"Could not parse parameters for matching string '{Name}'! Format must be '<min>..<max>', '<min>..', '..<max>', or '<value>'. Skipping...", DebugType.Developer);
                        return (false);
                    }
                    max = (min.CompareTo(max) < 0) ? max : min;
                    return (min.CompareTo(value) <= 0 && max.CompareTo(value) >= 0);
                default:
                    DebugHelper.LogWarning($"Attempted to evaluate range with invalid matching string '{Name}'! Format must be '<min>..<max>', '<min>..', '..<max>', or '<value>'. Skipping...", DebugType.Developer);
                    return (false);
            }
        }

        public static bool TryConvert<T>(string parameter, out T value)
        {
            value = default;
            try
            {
                value = (T)Convert.ChangeType(parameter, typeof(T), CultureInfo.InvariantCulture);
                return (true);
            }
            catch (Exception e)
            {
                DebugHelper.LogError($"Could not parse parameter '{parameter}' of type '{value.GetType()}': {e}", DebugType.Developer);
                return (false);
            }
        }

        public static implicit operator StringWithRarity(Vector2WithRarity matchingVector)
        {
            return new($"{matchingVector.Min}..{matchingVector.Max}", matchingVector.Rarity);
        }
    }
}