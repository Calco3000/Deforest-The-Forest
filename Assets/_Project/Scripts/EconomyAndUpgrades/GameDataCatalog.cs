using DeforestTheForest.Machines;
using DeforestTheForest.TreesAndLogs;

namespace DeforestTheForest.EconomyAndUpgrades
{
    /// <summary>
    /// Step 1 seed data for trees, vehicles, and recipes. Use when creating ScriptableObject assets
    /// in the editor builder or when applying catalog defaults at authoring time.
    /// </summary>
    public static class GameDataCatalog
    {
        public readonly struct TreeSeed
        {
            public readonly string TreeId;
            public readonly string DisplayName;
            public readonly TreeSpeciesTier Tier;
            public readonly int RequiredToolTier;
            public readonly float MaxHealth;
            public readonly float BuckingHealthPerCut;
            public readonly int LogSegmentCount;
            public readonly float DebarkWorkRequired;
            public readonly double BaseLogValue;
            public readonly float DebarkedValueMultiplier;
            public readonly double BarkScrapValue;

            public TreeSeed(
                string treeId,
                string displayName,
                TreeSpeciesTier tier,
                int requiredToolTier,
                float maxHealth,
                float buckingHealthPerCut,
                int logSegmentCount,
                float debarkWorkRequired,
                double baseLogValue,
                float debarkedValueMultiplier,
                double barkScrapValue)
            {
                TreeId = treeId;
                DisplayName = displayName;
                Tier = tier;
                RequiredToolTier = requiredToolTier;
                MaxHealth = maxHealth;
                BuckingHealthPerCut = buckingHealthPerCut;
                LogSegmentCount = logSegmentCount;
                DebarkWorkRequired = debarkWorkRequired;
                BaseLogValue = baseLogValue;
                DebarkedValueMultiplier = debarkedValueMultiplier;
                BarkScrapValue = barkScrapValue;
            }
        }

        public readonly struct VehicleSeed
        {
            public readonly string VehicleId;
            public readonly string DisplayName;
            public readonly string Description;
            public readonly double BasePurchaseCost;
            public readonly float WorkDurationSeconds;
            public readonly float UnloadDurationSeconds;
            public readonly int CargoCapacity;
            public readonly float MoveSpeed;

            public VehicleSeed(
                string vehicleId,
                string displayName,
                string description,
                double basePurchaseCost,
                float workDurationSeconds,
                float unloadDurationSeconds,
                int cargoCapacity,
                float moveSpeed)
            {
                VehicleId = vehicleId;
                DisplayName = displayName;
                Description = description;
                BasePurchaseCost = basePurchaseCost;
                WorkDurationSeconds = workDurationSeconds;
                UnloadDurationSeconds = unloadDurationSeconds;
                CargoCapacity = cargoCapacity;
                MoveSpeed = moveSpeed;
            }
        }

        public readonly struct RecipeSeed
        {
            public readonly string RecipeId;
            public readonly string DisplayName;
            public readonly string Description;
            public readonly float CraftTimeSeconds;
            public readonly RecipeInputKind InputKind;
            public readonly int InputAmount;
            public readonly double OutputValue;

            public RecipeSeed(
                string recipeId,
                string displayName,
                string description,
                float craftTimeSeconds,
                RecipeInputKind inputKind,
                int inputAmount,
                double outputValue)
            {
                RecipeId = recipeId;
                DisplayName = displayName;
                Description = description;
                CraftTimeSeconds = craftTimeSeconds;
                InputKind = inputKind;
                InputAmount = inputAmount;
                OutputValue = outputValue;
            }
        }

        /// <summary>Oak → Pine → Redwood → Ironwood progression species.</summary>
        public static readonly TreeSeed[] Trees =
        {
            new TreeSeed("oak", "Oak", TreeSpeciesTier.Oak, 1, 45f, 15f, 3, 20f, 12d, 1.6f, 3d),
            new TreeSeed("pine", "Pine", TreeSpeciesTier.Pine, 2, 70f, 22f, 4, 28f, 28d, 1.7f, 5d),
            new TreeSeed("redwood", "Redwood", TreeSpeciesTier.Redwood, 3, 130f, 35f, 5, 42f, 85d, 1.85f, 12d),
            new TreeSeed("ironwood", "Ironwood", TreeSpeciesTier.Ironwood, 4, 220f, 50f, 6, 60f, 250d, 2.1f, 30d)
        };

        /// <summary>Pickup Truck → Forest Harvester → Heavy Logging Truck → Mega Saw-Crawler.</summary>
        public static readonly VehicleSeed[] Vehicles =
        {
            new VehicleSeed("pickup_truck", "Pickup Truck", "Light hauler for early depot runs.", 100d, 6f, 1.5f, 4, 7f),
            new VehicleSeed("forest_harvester", "Forest Harvester", "Chops and loads mid-tier stands.", 500d, 8f, 2f, 8, 6f),
            new VehicleSeed("heavy_logging_truck", "Heavy Logging Truck", "High-capacity trunk hauler.", 2000d, 10f, 2.5f, 16, 5.5f),
            new VehicleSeed("mega_saw_crawler", "Mega Saw-Crawler", "End-game crawler with onboard saws.", 10000d, 12f, 3f, 32, 4.5f)
        };

        /// <summary>
        /// Raw Log (base) plus Firewood, Planks, Paper, Furniture, Bio-Fuel with Step 1 timings/values.
        /// </summary>
        public static readonly RecipeSeed[] Recipes =
        {
            new RecipeSeed("raw_log", "Raw Log", "Base resource; sold raw or fed into other recipes.", 0f, RecipeInputKind.None, 0, 0d),
            new RecipeSeed("firewood", "Firewood", "Split logs for quick cash.", 1.5f, RecipeInputKind.RawLog, 1, 3d),
            new RecipeSeed("planks", "Planks", "Milled boards from raw logs.", 2f, RecipeInputKind.RawLog, 2, 10d),
            new RecipeSeed("paper", "Paper", "Pulped planks pressed into paper.", 3.5f, RecipeInputKind.Plank, 2, 30d),
            new RecipeSeed("furniture", "Furniture", "Finished goods from quality planks.", 5f, RecipeInputKind.Plank, 3, 95d),
            new RecipeSeed("bio_fuel", "Bio-Fuel", "Refined fuel distilled from raw logs.", 6f, RecipeInputKind.RawLog, 4, 40d)
        };
    }
}
