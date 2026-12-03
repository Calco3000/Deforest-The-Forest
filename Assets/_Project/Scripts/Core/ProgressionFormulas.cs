using System;

namespace DeforestTheForest.Core
{
    /// <summary>
    /// Shared continuous-progression formulas used by GameManager, upgrades, vehicles, machines, and bays.
    /// </summary>
    public static class ProgressionFormulas
    {
        /// <summary>Growth factor for player/stat upgrades.</summary>
        public const double StatsGrowthFactor = 1.15d;

        /// <summary>Growth factor for vehicles, machines, and bays.</summary>
        public const double VehicleMachineBayGrowthFactor = 1.45d;

        /// <summary>
        /// Scaled purchase/upgrade cost: <c>baseCost * growthFactor^level</c>.
        /// </summary>
        public static double GetScaledCost(double baseCost, double growthFactor, int level)
        {
            int safeLevel = Math.Max(0, level);
            double safeBase = Math.Max(0d, baseCost);
            double safeGrowth = growthFactor < 1d ? 1d : growthFactor;
            return safeBase * Math.Pow(safeGrowth, safeLevel);
        }

        /// <summary>Stat upgrade cost using the 1.15 growth factor.</summary>
        public static double GetStatUpgradeCost(double baseCost, int level)
        {
            return GetScaledCost(baseCost, StatsGrowthFactor, level);
        }

        /// <summary>Vehicle / machine / bay cost using the 1.45 growth factor.</summary>
        public static double GetVehicleMachineBayCost(double baseCost, int level)
        {
            return GetScaledCost(baseCost, VehicleMachineBayGrowthFactor, level);
        }

        /// <summary>
        /// XP required to reach the given level: <c>Floor(100 * level^1.6)</c>.
        /// Level 0 returns 0.
        /// </summary>
        public static double GetXpRequiredForLevel(int level)
        {
            if (level <= 0)
            {
                return 0d;
            }

            return Math.Floor(100d * Math.Pow(level, 1.6d));
        }
    }
}
