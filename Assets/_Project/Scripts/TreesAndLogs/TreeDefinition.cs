using UnityEngine;
using DeforestTheForest.Audio;

namespace DeforestTheForest.TreesAndLogs
{
    /// <summary>Progression species for Step 1 data coverage (Oak → Pine → Redwood → Ironwood).</summary>
    public enum TreeSpeciesTier
    {
        Oak = 1,
        Pine = 2,
        Redwood = 3,
        Ironwood = 4
    }

    [CreateAssetMenu(menuName = "Deforest The Forest/Trees/Tree Definition", fileName = "TreeDef_New")]
    public class TreeDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string treeId = "jungle_cedar";
        [SerializeField] private string displayName = "Jungle Cedar";
        [Tooltip("Progression tier for catalog species (Oak=1 … Ironwood=4). 0 = unassigned / legacy.")]
        [SerializeField] private int speciesTier;
        [Tooltip("Minimum ToolDefinition.ToolTier required to chop this tree.")]
        [Min(1)]
        [SerializeField] private int requiredToolTier = 1;

        [Header("Durability & Bucking")]
        [Min(1f)]
        [SerializeField] private float maxHealth = 60f;
        [Tooltip("Chop work required per cut when bucking the fallen trunk into logs.")]
        [Min(1f)]
        [SerializeField] private float buckingHealthPerCut = 20f;
        [Tooltip("Number of physical LogPiece objects spawned when the fallen trunk is bucked.")]
        [Range(1, 12)]
        [SerializeField] private int logSegmentCount = 3;
        [Tooltip("Fallback spacing in meters along the trunk when explicit buckCutPoints are not assigned.")]
        [Min(0.5f)]
        [SerializeField] private float logLength = 2.2f;

        [Header("Debarking & Economy")]
        [Tooltip("Total debark work needed to fully strip a log of this wood type.")]
        [Min(1f)]
        [SerializeField] private float debarkWorkRequired = 30f;
        [SerializeField] private double baseLogValue = 15d;
        [Tooltip("Sale multiplier applied when a log has been fully debarked.")]
        [Min(1f)]
        [SerializeField] private float debarkedValueMultiplier = 1.8f;
        [SerializeField] private double barkScrapValue = 4d;

        [Header("Physics & Prefabs")]
        [SerializeField] private GameObject logPiecePrefab;
        [Tooltip("Optional physical bark scrap spawned when debarking completes.")]
        [SerializeField] private GameObject barkScrapPrefab;
        [SerializeField] private float toppleForce = 8f;
        [SerializeField] private float toppleTorque = 18f;

        [Header("Visuals")]
        [SerializeField] private Material barkMaterial;
        [SerializeField] private Material debarkedWoodMaterial;
        [SerializeField] private GameObject woodChipVfxPrefab;
        [SerializeField] private GameObject barkPeelVfxPrefab;

        [Header("Audio Cues")]
        [SerializeField] private AudioCueDefinition chopHitCue;
        [SerializeField] private AudioCueDefinition treeCreakCue;
        [SerializeField] private AudioCueDefinition treeFallCue;
        [SerializeField] private AudioCueDefinition buckSplitCue;
        [SerializeField] private AudioCueDefinition debarkScrapeCue;
        [SerializeField] private AudioCueDefinition debarkCompleteCue;

        public string TreeId => treeId;
        public string DisplayName => displayName;
        public int SpeciesTier => speciesTier;
        public int RequiredToolTier => requiredToolTier;
        public float MaxHealth => maxHealth;
        public float BuckingHealthPerCut => buckingHealthPerCut;
        public int LogSegmentCount => logSegmentCount;
        public float LogLength => logLength;
        public float DebarkWorkRequired => debarkWorkRequired;
        public double BaseLogValue => baseLogValue;
        public float DebarkedValueMultiplier => debarkedValueMultiplier;
        public double BarkScrapValue => barkScrapValue;
        public GameObject LogPiecePrefab => logPiecePrefab;
        public GameObject BarkScrapPrefab => barkScrapPrefab;
        public float ToppleForce => toppleForce;
        public float ToppleTorque => toppleTorque;
        public Material BarkMaterial => barkMaterial;
        public Material DebarkedWoodMaterial => debarkedWoodMaterial;
        public GameObject WoodChipVfxPrefab => woodChipVfxPrefab;
        public GameObject BarkPeelVfxPrefab => barkPeelVfxPrefab;
        public AudioCueDefinition ChopHitCue => chopHitCue;
        public AudioCueDefinition TreeCreakCue => treeCreakCue;
        public AudioCueDefinition TreeFallCue => treeFallCue;
        public AudioCueDefinition BuckSplitCue => buckSplitCue;
        public AudioCueDefinition DebarkScrapeCue => debarkScrapeCue;
        public AudioCueDefinition DebarkCompleteCue => debarkCompleteCue;

        /// <summary>
        /// Applies catalog seed values (Oak/Pine/Redwood/Ironwood). Used by editor tooling.
        /// </summary>
        public void ApplySeed(
            string id,
            string name,
            TreeSpeciesTier tier,
            int toolTier,
            float health,
            float buckingPerCut,
            int segments,
            float debarkWork,
            double logValue,
            float debarkedMultiplier,
            double scrapValue)
        {
            treeId = id;
            displayName = name;
            speciesTier = (int)tier;
            requiredToolTier = toolTier;
            maxHealth = health;
            buckingHealthPerCut = buckingPerCut;
            logSegmentCount = segments;
            debarkWorkRequired = debarkWork;
            baseLogValue = logValue;
            debarkedValueMultiplier = debarkedMultiplier;
            barkScrapValue = scrapValue;
        }

        private void OnValidate()
        {
            if (baseLogValue < 1d) baseLogValue = 1d;
            if (barkScrapValue < 0d) barkScrapValue = 0d;
            if (speciesTier < 0) speciesTier = 0;
        }
    }
}
