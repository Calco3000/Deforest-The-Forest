using System;
using System.Collections.Generic;
using UnityEngine;
using DeforestTheForest.EconomyAndUpgrades;

namespace DeforestTheForest.TreesAndLogs
{
    /// <summary>
    /// The 100,000 terrain trees are the forest. The ones in reach of the axe become
    /// real choppable trees, then go back to terrain instances when the player walks off.
    /// </summary>
    public class ForestZoneStreamer : MonoBehaviour
    {
        private struct LiveChop
        {
            public int Index;
            public GameObject Object;
            public bool Felled;
            public float Width;
            public float Height;
        }

        private const float PromoteRadius = 9f;
        private const float ReleaseRadius = 14f;
        private const int MaxLive = 24;

        [SerializeField] private GameObject cedarPrefab;
        [SerializeField] private GameObject mahoganyPrefab;
        [SerializeField] private Terrain terrain;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform player;
        [SerializeField] private double xpPerFelledTree = 18d;

        public const int ClearGoal = 100000;

        private readonly List<LiveChop> _live = new List<LiveChop>();
        private readonly HashSet<int> _liveIds = new HashSet<int>();
        private Material _windLeaf;
        private Transform _folder;
        private int _felled;
        private int _logs;
        private float _refreshTimer;
        private bool _runtimeTerrainReady;

        public int TreesFelled => _felled;
        public int LogsBuckled => _logs;
        public int ZonesUnlocked => 1;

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
            _folder = new GameObject("TreesInReach").transform;
            _folder.SetParent(transform, false);
            OnProgressChanged?.Invoke(_felled, _logs, null);
        }

        private void Update()
        {
            _refreshTimer -= Time.deltaTime;
            if (_refreshTimer > 0f || player == null)
            {
                return;
            }

            _refreshTimer = 0.45f;
            RefreshPromotion();
        }

        private void HandleAnyFelled(ChopableTree tree)
        {
            _felled++;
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
                for (int i = 0; i < _live.Count; i++)
                {
                    LiveChop live = _live[i];
                    if (live.Object == tree.gameObject)
                    {
                        live.Felled = true;
                        _live[i] = live;
                        break;
                    }
                }
            }

            OnProgressChanged?.Invoke(_felled, _logs, null);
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

        private void RefreshPromotion()
        {
            EnsureRuntimeTerrain();
            if (terrain == null || terrain.terrainData == null)
            {
                return;
            }

            TerrainData data = terrain.terrainData;
            TreeInstance[] instances = data.treeInstances;
            if (instances == null || instances.Length == 0)
            {
                return;
            }

            Vector3 origin = terrain.transform.position;
            Vector3 size = data.size;
            Vector3 playerPos = player.position;
            bool dirty = ReleaseFarTrees(instances, origin, size);

            int spawned = 0;
            float best = PromoteRadius * PromoteRadius;
            for (int n = 0; n < MaxLive && spawned < 6; n++)
            {
                int found = -1;
                float foundSqr = best;
                for (int i = 0; i < instances.Length; i++)
                {
                    if (_liveIds.Contains(i) || instances[i].widthScale < 0.01f)
                    {
                        continue;
                    }

                    float x = origin.x + instances[i].position.x * size.x;
                    float z = origin.z + instances[i].position.z * size.z;
                    float dx = x - playerPos.x;
                    float dz = z - playerPos.z;
                    float sqr = dx * dx + dz * dz;
                    if (sqr < foundSqr)
                    {
                        foundSqr = sqr;
                        found = i;
                    }
                }

                if (found < 0)
                {
                    break;
                }

                if (!Promote(instances, found, origin, size))
                {
                    _liveIds.Add(found);
                    continue;
                }

                spawned++;
                dirty = true;
            }

            if (dirty)
            {
                data.SetTreeInstances(instances, true);
            }
        }

        private bool ReleaseFarTrees(TreeInstance[] instances, Vector3 origin, Vector3 size)
        {
            bool dirty = false;
            float limit = ReleaseRadius * ReleaseRadius;
            Vector2 playerFlat = new Vector2(player.position.x, player.position.z);
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                LiveChop live = _live[i];
                float x = origin.x + instances[live.Index].position.x * size.x;
                float z = origin.z + instances[live.Index].position.z * size.z;
                float sqr = (new Vector2(x, z) - playerFlat).sqrMagnitude;
                if (sqr <= limit)
                {
                    continue;
                }

                if (!live.Felled && live.Index >= 0 && live.Index < instances.Length)
                {
                    TreeInstance inst = instances[live.Index];
                    inst.widthScale = live.Width;
                    inst.heightScale = live.Height;
                    instances[live.Index] = inst;
                    dirty = true;
                }

                if (live.Object != null)
                {
                    Destroy(live.Object);
                }

                _liveIds.Remove(live.Index);
                _live.RemoveAt(i);
            }

            return dirty;
        }

        private bool Promote(TreeInstance[] instances, int index, Vector3 origin, Vector3 size)
        {
            TreeInstance inst = instances[index];
            TreePrototype[] prototypes = terrain.terrainData.treePrototypes;
            GameObject visualPrefab = prototypes != null && inst.prototypeIndex >= 0 && inst.prototypeIndex < prototypes.Length
                ? prototypes[inst.prototypeIndex].prefab
                : null;
            if (visualPrefab == null)
            {
                return false;
            }

            float x = origin.x + inst.position.x * size.x;
            float z = origin.z + inst.position.z * size.z;
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + origin.y;
            bool twisted = visualPrefab.name.IndexOf("Twisted", StringComparison.OrdinalIgnoreCase) >= 0;
            GameObject templateObject = twisted ? mahoganyPrefab : cedarPrefab;
            ChopableTree template = templateObject != null ? templateObject.GetComponent<ChopableTree>() : null;

            GameObject root = new GameObject(visualPrefab.name);
            root.layer = templateObject != null ? templateObject.layer : 0;
            root.transform.SetParent(_folder, false);
            root.transform.position = new Vector3(x, y, z);
            root.transform.rotation = Quaternion.Euler(0f, inst.rotation * Mathf.Rad2Deg, 0f);

            GameObject stump = null;
            if (template != null)
            {
                Transform stumpSource = template.transform.Find("Stump");
                if (stumpSource != null)
                {
                    stump = Instantiate(stumpSource.gameObject, root.transform);
                    stump.SetActive(false);
                }
            }

            GameObject pivot = new GameObject("TrunkPivot");
            pivot.transform.SetParent(root.transform, false);
            Rigidbody body = pivot.AddComponent<Rigidbody>();
            body.mass = 80f;
            body.isKinematic = true;

            GameObject visual = Instantiate(visualPrefab, pivot.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = new Vector3(inst.widthScale, inst.heightScale, inst.widthScale);
            SetLayer(visual, root.layer);
            ApplyWind(visual);

            ChopableTree chop = root.AddComponent<ChopableTree>();
            chop.Bind(template, pivot.transform, body, stump);

            float width = inst.widthScale;
            float height = inst.heightScale;
            inst.widthScale = 0f;
            inst.heightScale = 0f;
            instances[index] = inst;

            _live.Add(new LiveChop
            {
                Index = index,
                Object = root,
                Width = width,
                Height = height
            });
            _liveIds.Add(index);
            return true;
        }

        private void ApplyWind(GameObject visual)
        {
            Shader shader = Shader.Find("Deforest/FoliageWind");
            if (shader == null)
            {
                return;
            }

            if (_windLeaf == null)
            {
                _windLeaf = new Material(shader) { name = "Mat_FoliageWindRuntime" };
            }

            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] shared = renderers[i].sharedMaterials;
                bool changed = false;
                for (int m = 0; m < shared.Length; m++)
                {
                    Material source = shared[m];
                    if (source == null || source.shader == null || source.shader.name.IndexOf("Leaves", StringComparison.Ordinal) < 0)
                    {
                        continue;
                    }

                    if (_windLeaf.mainTexture == null)
                    {
                        _windLeaf.mainTexture = source.mainTexture;
                        _windLeaf.color = source.color;
                        if (source.HasProperty("_Cutoff"))
                        {
                            _windLeaf.SetFloat("_Cutoff", source.GetFloat("_Cutoff"));
                        }
                    }

                    shared[m] = _windLeaf;
                    changed = true;
                }

                if (changed)
                {
                    renderers[i].sharedMaterials = shared;
                }
            }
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

        private static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            Transform transform = go.transform;
            for (int i = 0; i < transform.childCount; i++)
            {
                SetLayer(transform.GetChild(i).gameObject, layer);
            }
        }
    }
}
