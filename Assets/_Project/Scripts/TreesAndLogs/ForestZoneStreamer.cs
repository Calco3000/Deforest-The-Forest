using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DeforestTheForest.EconomyAndUpgrades;

namespace DeforestTheForest.TreesAndLogs
{
    /// <summary>
    /// Spawns real choppable trees in rings that open as the player fells the forest.
    /// Distant rings stay inactive until the player walks up to them, so the huge
    /// background of terrain trees can stay dense without thousands of live prefabs.
    /// </summary>
    public class ForestZoneStreamer : MonoBehaviour
    {
        private struct Zone
        {
            public float Inner;
            public float Outer;
            public int Count;
            public int UnlockFells;
            public int Seed;
        }

        private sealed class TrackedTree
        {
            public GameObject Object;
            public Vector2 Flat;
            public bool Felled;
        }

        private static readonly Zone[] Zones =
        {
            new Zone { Inner = 36f, Outer = 78f, Count = 42, UnlockFells = 0, Seed = 4101 },
            new Zone { Inner = 78f, Outer = 155f, Count = 56, UnlockFells = 8, Seed = 4102 },
            new Zone { Inner = 155f, Outer = 270f, Count = 70, UnlockFells = 22, Seed = 4103 },
            new Zone { Inner = 270f, Outer = 430f, Count = 80, UnlockFells = 45, Seed = 4104 },
            new Zone { Inner = 430f, Outer = 640f, Count = 90, UnlockFells = 80, Seed = 4105 }
        };

        private static readonly Vector2 CampCenter = new Vector2(3f, -6f);

        [SerializeField] private GameObject cedarPrefab;
        [SerializeField] private GameObject mahoganyPrefab;
        [SerializeField] private Terrain terrain;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform player;
        [SerializeField] private double xpPerFelledTree = 18d;
        [SerializeField] private float activeRadius = 135f;
        [SerializeField] private float disableRadius = 170f;

        public const int ClearGoal = 100000;

        private readonly List<TrackedTree> _trees = new List<TrackedTree>();
        private readonly List<Vector2> _occupied = new List<Vector2>();
        private int _nextZone;
        private int _felled;
        private int _logs;
        private bool _spawning;
        private float _refreshTimer;

        public int TreesFelled => _felled;
        public int LogsBuckled => _logs;
        public int ZonesUnlocked => _nextZone;

        private bool _runtimeTerrainReady;

        public event Action<int, int, string> OnProgressChanged;

        private void OnEnable()
        {
            ChopableTree.AnyTreeFelled += HandleAnyFelled;
            ChopableTree.AnyTreeBucked += HandleAnyBucked;
        }

        private void OnDisable()
        {
            ChopableTree.AnyTreeFelled -= HandleAnyFelled;
            ChopableTree.AnyTreeBucked -= HandleAnyBucked;
        }

        private void Start()
        {
            EnsureRuntimeTerrain();
            TryUnlock(null);
            OnProgressChanged?.Invoke(_felled, _logs, null);
        }

        private void Update()
        {
            _refreshTimer -= Time.deltaTime;
            if (_refreshTimer > 0f)
            {
                return;
            }

            _refreshTimer = 0.35f;
            RefreshActivity();
        }

        private void EnsureRuntimeTerrain()
        {
            if (_runtimeTerrainReady || terrain == null || terrain.terrainData == null)
            {
                return;
            }

            terrain.terrainData = Instantiate(terrain.terrainData);
            _runtimeTerrainReady = true;
        }

        private int ClearTerrainAround(Vector3 world)
        {
            EnsureRuntimeTerrain();
            if (terrain == null || terrain.terrainData == null)
            {
                return 0;
            }

            TerrainData data = terrain.terrainData;
            TreeInstance[] source = data.treeInstances;
            if (source == null || source.Length == 0)
            {
                return 0;
            }

            Vector3 origin = terrain.transform.position;
            Vector3 size = data.size;
            const float radius = 12f;
            float radiusSqr = radius * radius;
            List<TreeInstance> keep = new List<TreeInstance>(source.Length);
            int removed = 0;
            for (int i = 0; i < source.Length; i++)
            {
                TreeInstance inst = source[i];
                float x = origin.x + inst.position.x * size.x;
                float z = origin.z + inst.position.z * size.z;
                float dx = x - world.x;
                float dz = z - world.z;
                if (dx * dx + dz * dz <= radiusSqr)
                {
                    removed++;
                }
                else
                {
                    keep.Add(inst);
                }
            }

            if (removed > 0)
            {
                data.SetTreeInstances(keep.ToArray(), true);
            }

            return removed;
        }

        private void HandleAnyFelled(ChopableTree tree)
        {
            _felled++;
            if (tree != null)
            {
                _felled += ClearTerrainAround(tree.transform.position);
            }

            if (_felled > ClearGoal)
            {
                _felled = ClearGoal;
            }
            if (gameManager != null)
            {
                gameManager.AddXp(xpPerFelledTree);
            }

            if (tree != null)
            {
                for (int i = 0; i < _trees.Count; i++)
                {
                    if (_trees[i].Object == tree.gameObject)
                    {
                        _trees[i].Felled = true;
                        break;
                    }
                }
            }

            string notice = TryUnlock(null);
            OnProgressChanged?.Invoke(_felled, _logs, notice);
        }

        private void HandleAnyBucked(ChopableTree tree)
        {
            int segments = 1;
            if (tree != null && tree.Definition != null)
            {
                segments = Mathf.Max(1, tree.Definition.LogSegmentCount);
            }

            _logs += segments;
            OnProgressChanged?.Invoke(_felled, _logs, null);
        }

        private string TryUnlock(string pendingNotice)
        {
            if (_spawning || _nextZone >= Zones.Length)
            {
                return pendingNotice;
            }

            Zone zone = Zones[_nextZone];
            if (_felled < zone.UnlockFells)
            {
                return pendingNotice;
            }

            _nextZone++;
            _spawning = true;
            StartCoroutine(SpawnZone(zone));
            if (zone.UnlockFells <= 0)
            {
                return pendingNotice;
            }

            return "Deeper timber is open. Walk further into the rainforest to cut it.";
        }

        private IEnumerator SpawnZone(Zone zone)
        {
            Transform parent = new GameObject("ChopZone_" + zone.UnlockFells).transform;
            parent.SetParent(transform, false);

            System.Random random = new System.Random(zone.Seed);
            int placed = 0;
            int attempts = 0;
            int budget = zone.Count * 40;

            while (placed < zone.Count && attempts < budget)
            {
                attempts++;
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float radius = Mathf.Lerp(zone.Inner, zone.Outer, Mathf.Sqrt((float)random.NextDouble()));
                float x = CampCenter.x + Mathf.Cos(angle) * radius;
                float z = CampCenter.y + Mathf.Sin(angle) * radius;
                Vector2 flat = new Vector2(x, z);
                if (!TryAcceptPoint(flat, out float y))
                {
                    continue;
                }

                GameObject prefab = random.Next(2) == 0 ? cedarPrefab : mahoganyPrefab;
                if (prefab == null)
                {
                    Debug.LogError("[Deforest] ForestZoneStreamer is missing a chop-tree prefab.");
                    break;
                }

                GameObject instance = Instantiate(prefab, new Vector3(x, y, z), Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f), parent);
                instance.name = prefab.name;
                _occupied.Add(flat);
                _trees.Add(new TrackedTree { Object = instance, Flat = flat });
                placed++;

                if (placed % 8 == 0)
                {
                    RefreshActivity();
                    yield return null;
                }
            }

            RefreshActivity();
            _spawning = false;
            string notice = TryUnlock(null);
            if (!string.IsNullOrEmpty(notice))
            {
                OnProgressChanged?.Invoke(_felled, _logs, notice);
            }
        }

        private bool TryAcceptPoint(Vector2 flat, out float worldY)
        {
            worldY = 0f;
            const float minSpacing = 7.5f;
            for (int i = 0; i < _occupied.Count; i++)
            {
                if ((flat - _occupied[i]).sqrMagnitude < minSpacing * minSpacing)
                {
                    return false;
                }
            }

            if (terrain == null || terrain.terrainData == null)
            {
                return false;
            }

            Vector3 origin = terrain.transform.position;
            Vector3 size = terrain.terrainData.size;
            float u = (flat.x - origin.x) / size.x;
            float v = (flat.y - origin.z) / size.z;
            if (u < 0.02f || u > 0.98f || v < 0.02f || v > 0.98f)
            {
                return false;
            }

            if (terrain.terrainData.GetSteepness(u, v) > 36f)
            {
                return false;
            }

            worldY = terrain.SampleHeight(new Vector3(flat.x, 0f, flat.y)) + origin.y;
            return true;
        }

        private void RefreshActivity()
        {
            if (player == null)
            {
                return;
            }

            Vector2 playerFlat = new Vector2(player.position.x, player.position.z);
            float enableSqr = activeRadius * activeRadius;
            float disableSqr = disableRadius * disableRadius;
            float felledEnableSqr = 70f * 70f;
            float felledDisableSqr = 95f * 95f;

            for (int i = 0; i < _trees.Count; i++)
            {
                TrackedTree tracked = _trees[i];
                if (tracked.Object == null)
                {
                    continue;
                }

                float sqr = (tracked.Flat - playerFlat).sqrMagnitude;
                bool active = tracked.Object.activeSelf;
                float turnOff = tracked.Felled ? felledDisableSqr : disableSqr;
                float turnOn = tracked.Felled ? felledEnableSqr : enableSqr;
                if (active && sqr > turnOff)
                {
                    tracked.Object.SetActive(false);
                }
                else if (!active && sqr <= turnOn)
                {
                    tracked.Object.SetActive(true);
                }
            }
        }
    }
}
