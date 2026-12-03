using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeforestTheForest.EditorTools
{
    internal static class JungleEnvironmentBuilder
    {
        public const string TerrainObjectName = "JungleTerrain";

        private const string ArtRoot = VerticalSliceBuilder.Root + "/Art";
        private const string ModelFolder = ArtRoot + "/Models/Kenney/";
        private const string GroundTextureFolder = ArtRoot + "/Textures/Ground/";
        private const string CookiePath = ArtRoot + "/Textures/Lighting/Cookie_ForestDapple.png";
        private const string TerrainDataPath = VerticalSliceBuilder.Root + "/Data/Terrain/JungleTerrainData.asset";
        private const string SkyboxPath = VerticalSliceBuilder.Root + "/Materials/Mat_RainforestSky.mat";

        private const float TerrainSize = 300f;
        private const float TerrainHeight = 100f;
        private const float BaseOffset = 30f;
        private const int HeightmapResolution = 513;
        private const int AlphamapResolution = 256;

        private const float ClearingFlatRadius = 28f;
        private const float ClearingBlendRadius = 70f;
        private static readonly Vector2 ClearingCenter = new Vector2(3f, -6f);

        private const int UndergrowthTarget = 3200;
        private const float UndergrowthRadius = 115f;

        private static Material _leafDeep, _leafMid, _leafBright, _leafDark;
        private static Material _bark, _barkDark, _woodInner, _dirt, _shroomRed, _shroomTan, _rock;
        private static Terrain _terrain;

        public static Material LeafDeep => _leafDeep;
        public static Material LeafMid => _leafMid;

        private struct TreeSpec
        {
            public string Model;
            public Material Leaf;
            public float MinHeight;
            public float MaxHeight;
        }

        private struct PropSpec
        {
            public string Model;
            public Material Leaf;
            public float MinHeight;
            public float MaxHeight;
            public float Weight;
            public bool Solid;
            public bool Upright;
        }

        public static void Prepare()
        {
            _leafDeep = EnvMaterial("Mat_LeafDeep", new Color(0.06f, 0.30f, 0.10f));
            _leafMid = EnvMaterial("Mat_LeafMid", new Color(0.13f, 0.40f, 0.12f));
            _leafBright = EnvMaterial("Mat_LeafBright", new Color(0.22f, 0.46f, 0.10f));
            _leafDark = EnvMaterial("Mat_LeafDark", new Color(0.04f, 0.20f, 0.08f));
            _bark = EnvMaterial("Mat_TrunkBark", new Color(0.26f, 0.18f, 0.11f));
            _barkDark = EnvMaterial("Mat_TrunkBarkDark", new Color(0.18f, 0.12f, 0.08f));
            _woodInner = EnvMaterial("Mat_WoodInner", new Color(0.62f, 0.47f, 0.30f));
            _dirt = EnvMaterial("Mat_PropDirt", new Color(0.24f, 0.17f, 0.10f));
            _shroomRed = EnvMaterial("Mat_ShroomRed", new Color(0.62f, 0.14f, 0.12f));
            _shroomTan = EnvMaterial("Mat_ShroomTan", new Color(0.70f, 0.52f, 0.36f));
            _rock = EnvMaterial("Mat_PropRock", new Color(0.30f, 0.31f, 0.30f));

            ConfigureTexture(GroundTextureFolder + "Ground037_1K-JPG_NormalGL.jpg", TextureImporterType.NormalMap);
            ConfigureTexture(GroundTextureFolder + "Moss002_1K-JPG_NormalGL.jpg", TextureImporterType.NormalMap);
            ConfigureTexture(GroundTextureFolder + "Ground071_1K-JPG_NormalGL.jpg", TextureImporterType.NormalMap);
            ConfigureTexture(GroundTextureFolder + "Rock030_1K-JPG_NormalGL.jpg", TextureImporterType.NormalMap);
            ConfigureTexture(CookiePath, TextureImporterType.Cookie);
        }

        public static GameObject GetChopTreeVisual(string model, Material leaf)
        {
            return VerticalSliceBuilder.GetPrefab("Environment/ChopVisual_" + model, () => BuildWrapper("ChopVisual_" + model, model, leaf, ColliderKind.None));
        }

        public static float GroundY(float x, float z)
        {
            if (_terrain == null)
            {
                return 0f;
            }

            return _terrain.SampleHeight(new Vector3(x, 0f, z)) + _terrain.transform.position.y;
        }

        public static void BuildTerrain()
        {
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(TerrainDataPath);
            if (data == null)
            {
                data = CreateTerrainData();
            }

            GameObject terrainObject = Terrain.CreateTerrainGameObject(data);
            terrainObject.name = TerrainObjectName;
            terrainObject.transform.position = new Vector3(-TerrainSize * 0.5f, -BaseOffset, -TerrainSize * 0.5f);

            _terrain = terrainObject.GetComponent<Terrain>();
            _terrain.treeDistance = 350f;
            _terrain.drawInstanced = true;
            _terrain.heightmapPixelError = 6f;
        }

        public static void ApplyAtmosphere(Light sun)
        {
            sun.color = new Color(1f, 0.92f, 0.76f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.9f;
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            Texture2D cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(CookiePath);
            if (cookie != null)
            {
                sun.cookie = cookie;
                sun.cookieSize = 22f;
            }

            RenderSettings.sun = sun;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.26f, 0.34f, 0.30f);
            RenderSettings.fogDensity = 0.018f;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.33f, 0.29f);
            RenderSettings.ambientEquatorColor = new Color(0.13f, 0.19f, 0.15f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.08f, 0.05f);

            Material sky = GetSkyboxMaterial();
            if (sky != null)
            {
                RenderSettings.skybox = sky;
            }

            DynamicGI.UpdateEnvironment();
        }

        public static void ScatterUndergrowth()
        {
            if (_terrain == null)
            {
                return;
            }

            PropSpec[] props = BuildPropSpecs();
            GameObject[] wrappers = new GameObject[props.Length];
            float totalWeight = 0f;
            for (int i = 0; i < props.Length; i++)
            {
                PropSpec spec = props[i];
                ColliderKind kind = spec.Solid ? ColliderKind.Box : ColliderKind.None;
                string wrapperName = "Prop_" + spec.Model;
                wrappers[i] = VerticalSliceBuilder.GetPrefab("Environment/" + wrapperName, () => BuildWrapper(wrapperName, spec.Model, spec.Leaf, kind));
                totalWeight += spec.Weight;
            }

            GameObject root = new GameObject("Undergrowth");
            System.Random random = new System.Random(4711);
            int placed = 0;
            int attempts = 0;
            float half = TerrainSize * 0.5f;

            while (placed < UndergrowthTarget && attempts < UndergrowthTarget * 12)
            {
                attempts++;
                float x = Mathf.Lerp(-UndergrowthRadius, UndergrowthRadius, (float)random.NextDouble()) + ClearingCenter.x;
                float z = Mathf.Lerp(-UndergrowthRadius, UndergrowthRadius, (float)random.NextDouble()) + ClearingCenter.y;
                if (Mathf.Abs(x) > half - 2f || Mathf.Abs(z) > half - 2f)
                {
                    continue;
                }

                float distance = Vector2.Distance(new Vector2(x, z), ClearingCenter);
                if (distance > UndergrowthRadius || distance < ClearingFlatRadius * 0.8f)
                {
                    continue;
                }

                float density = Mathf.Lerp(0.35f, 1f, Noise(x, z, 1f / 18f, 2, 5f));
                float nearClearing = Mathf.InverseLerp(ClearingFlatRadius * 0.8f, ClearingFlatRadius + 20f, distance);
                if ((float)random.NextDouble() > density * Mathf.Lerp(0.35f, 1f, nearClearing))
                {
                    continue;
                }

                int index = PickWeighted(props, totalWeight, (float)random.NextDouble());
                PropSpec spec = props[index];

                float slope = _terrain.terrainData.GetSteepness((x + half) / TerrainSize, (z + half) / TerrainSize);
                if (slope > 48f || (spec.Solid && slope > 30f))
                {
                    continue;
                }

                float height = Mathf.Lerp(spec.MinHeight, spec.MaxHeight, (float)random.NextDouble());
                float wide = Mathf.Lerp(0.85f, 1.25f, (float)random.NextDouble());
                float yaw = (float)random.NextDouble() * 360f;
                float tilt = spec.Upright ? 0f : Mathf.Lerp(-6f, 6f, (float)random.NextDouble());

                GameObject instance = Object.Instantiate(wrappers[index], root.transform);
                instance.name = spec.Model;
                instance.transform.position = new Vector3(x, GroundY(x, z) - 0.03f, z);
                instance.transform.rotation = Quaternion.Euler(tilt, yaw, tilt * 0.5f);
                instance.transform.localScale = new Vector3(height * wide, height, height * wide);
                MarkStatic(instance);
                placed++;
            }

            GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic);
        }

        private enum ColliderKind
        {
            None,
            TrunkCapsule,
            Box
        }

        private static PropSpec[] BuildPropSpecs()
        {
            return new[]
            {
                new PropSpec { Model = "plant_bushDetailed", Leaf = _leafMid, MinHeight = 0.9f, MaxHeight = 1.7f, Weight = 5f },
                new PropSpec { Model = "plant_bushLarge", Leaf = _leafDeep, MinHeight = 1.0f, MaxHeight = 2.0f, Weight = 4f },
                new PropSpec { Model = "plant_bush", Leaf = _leafMid, MinHeight = 0.7f, MaxHeight = 1.3f, Weight = 3f },
                new PropSpec { Model = "plant_flatTall", Leaf = _leafBright, MinHeight = 0.8f, MaxHeight = 1.6f, Weight = 5f },
                new PropSpec { Model = "plant_flatShort", Leaf = _leafMid, MinHeight = 0.5f, MaxHeight = 1.1f, Weight = 4f },
                new PropSpec { Model = "grass_large", Leaf = _leafBright, MinHeight = 0.5f, MaxHeight = 1.0f, Weight = 6f },
                new PropSpec { Model = "grass_leafsLarge", Leaf = _leafDeep, MinHeight = 0.4f, MaxHeight = 0.8f, Weight = 5f },
                new PropSpec { Model = "mushroom_redGroup", Leaf = _leafMid, MinHeight = 0.2f, MaxHeight = 0.4f, Weight = 0.5f, Upright = true },
                new PropSpec { Model = "mushroom_tanGroup", Leaf = _leafMid, MinHeight = 0.2f, MaxHeight = 0.4f, Weight = 0.5f, Upright = true },
                new PropSpec { Model = "rock_largeA", Leaf = _leafDark, MinHeight = 0.5f, MaxHeight = 0.9f, Weight = 0.6f, Solid = true, Upright = true },
                new PropSpec { Model = "rock_largeB", Leaf = _leafDark, MinHeight = 0.5f, MaxHeight = 0.9f, Weight = 0.6f, Solid = true, Upright = true },
                new PropSpec { Model = "rock_tallA", Leaf = _leafDark, MinHeight = 1.2f, MaxHeight = 2.2f, Weight = 0.4f, Solid = true, Upright = true },
                new PropSpec { Model = "log_large", Leaf = _leafMid, MinHeight = 0.4f, MaxHeight = 0.6f, Weight = 0.5f, Solid = true, Upright = true },
                new PropSpec { Model = "stump_oldTall", Leaf = _leafMid, MinHeight = 0.6f, MaxHeight = 1.0f, Weight = 0.4f, Solid = true, Upright = true },
                new PropSpec { Model = "stump_round", Leaf = _leafMid, MinHeight = 0.4f, MaxHeight = 0.7f, Weight = 0.3f, Solid = true, Upright = true }
            };
        }

        private static TreeSpec[] BuildTreeSpecs()
        {
            return new[]
            {
                new TreeSpec { Model = "tree_tall", Leaf = _leafDeep, MinHeight = 15f, MaxHeight = 26f },
                new TreeSpec { Model = "tree_default", Leaf = _leafMid, MinHeight = 12f, MaxHeight = 21f },
                new TreeSpec { Model = "tree_fat", Leaf = _leafDeep, MinHeight = 10f, MaxHeight = 17f },
                new TreeSpec { Model = "tree_oak", Leaf = _leafMid, MinHeight = 10f, MaxHeight = 17f },
                new TreeSpec { Model = "tree_palmTall", Leaf = _leafBright, MinHeight = 9f, MaxHeight = 16f },
                new TreeSpec { Model = "tree_palmDetailedTall", Leaf = _leafBright, MinHeight = 9f, MaxHeight = 16f }
            };
        }

        private static int PickWeighted(PropSpec[] props, float totalWeight, float roll)
        {
            float target = roll * totalWeight;
            float accumulated = 0f;
            for (int i = 0; i < props.Length; i++)
            {
                accumulated += props[i].Weight;
                if (target <= accumulated)
                {
                    return i;
                }
            }

            return props.Length - 1;
        }

        private static TerrainData CreateTerrainData()
        {
            TerrainData data = new TerrainData();
            AssetDatabase.CreateAsset(data, TerrainDataPath);

            data.heightmapResolution = HeightmapResolution;
            data.size = new Vector3(TerrainSize, TerrainHeight, TerrainSize);

            float[,] heights = new float[HeightmapResolution, HeightmapResolution];
            float step = TerrainSize / (HeightmapResolution - 1);
            for (int zi = 0; zi < HeightmapResolution; zi++)
            {
                for (int xi = 0; xi < HeightmapResolution; xi++)
                {
                    float wx = -TerrainSize * 0.5f + xi * step;
                    float wz = -TerrainSize * 0.5f + zi * step;
                    heights[zi, xi] = Mathf.Clamp01((HeightMeters(wx, wz) + BaseOffset) / TerrainHeight);
                }
            }

            data.SetHeights(0, 0, heights);

            data.terrainLayers = new[]
            {
                MakeLayer("TerrainLayer_ForestFloor", "Ground037", 9f, 0.05f),
                MakeLayer("TerrainLayer_Moss", "Moss002", 7f, 0.05f),
                MakeLayer("TerrainLayer_Mud", "Ground071", 9f, 0.02f),
                MakeLayer("TerrainLayer_Rock", "Rock030", 12f, 0.1f)
            };

            data.alphamapResolution = AlphamapResolution;
            data.SetAlphamaps(0, 0, BuildSplatmap(data));

            ScatterTrees(data);

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }

        private static float[,,] BuildSplatmap(TerrainData data)
        {
            float[,,] alpha = new float[AlphamapResolution, AlphamapResolution, 4];
            for (int zi = 0; zi < AlphamapResolution; zi++)
            {
                for (int xi = 0; xi < AlphamapResolution; xi++)
                {
                    float u = xi / (float)(AlphamapResolution - 1);
                    float v = zi / (float)(AlphamapResolution - 1);
                    float wx = -TerrainSize * 0.5f + u * TerrainSize;
                    float wz = -TerrainSize * 0.5f + v * TerrainSize;
                    float slope = data.GetSteepness(u, v);
                    float distance = Vector2.Distance(new Vector2(wx, wz), ClearingCenter);

                    float clearing = Mathf.Clamp01(1f - Mathf.InverseLerp(ClearingFlatRadius * 0.55f, ClearingFlatRadius + 8f, distance));
                    float rock = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(26f, 40f, slope));
                    float mud = Mathf.Clamp01(clearing * 0.9f + Mathf.InverseLerp(0.6f, 0.78f, Noise(wx, wz, 1f / 30f, 3, 91f)) * 0.6f);
                    float moss = Mathf.InverseLerp(0.45f, 0.65f, Noise(wx, wz, 1f / 22f, 3, 71f)) * 0.85f;

                    float w0 = 1f;
                    float w1 = moss;
                    float w2 = mud * 1.5f;
                    float w3 = rock * 3f;
                    float sum = w0 + w1 + w2 + w3;

                    alpha[zi, xi, 0] = w0 / sum;
                    alpha[zi, xi, 1] = w1 / sum;
                    alpha[zi, xi, 2] = w2 / sum;
                    alpha[zi, xi, 3] = w3 / sum;
                }
            }

            return alpha;
        }

        private static void ScatterTrees(TerrainData data)
        {
            TreeSpec[] specs = BuildTreeSpecs();
            TreePrototype[] prototypes = new TreePrototype[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                TreeSpec spec = specs[i];
                string wrapperName = "BgTree_" + spec.Model;
                GameObject wrapper = VerticalSliceBuilder.GetPrefab("Environment/" + wrapperName, () => BuildWrapper(wrapperName, spec.Model, spec.Leaf, ColliderKind.TrunkCapsule));
                prototypes[i] = new TreePrototype { prefab = wrapper, bendFactor = 0f };
            }

            data.treePrototypes = prototypes;

            System.Random random = new System.Random(1337);
            List<TreeInstance> instances = new List<TreeInstance>();
            const float spacing = 6.5f;
            int cells = Mathf.FloorToInt(TerrainSize / spacing);

            for (int cz = 0; cz < cells; cz++)
            {
                for (int cx = 0; cx < cells; cx++)
                {
                    float wx = -TerrainSize * 0.5f + (cx + (float)random.NextDouble()) * spacing;
                    float wz = -TerrainSize * 0.5f + (cz + (float)random.NextDouble()) * spacing;
                    float distance = Vector2.Distance(new Vector2(wx, wz), ClearingCenter);
                    if (distance < ClearingFlatRadius + 5f)
                    {
                        continue;
                    }

                    float cluster = Mathf.Lerp(0.45f, 1f, Noise(wx, wz, 1f / 45f, 2, 23f));
                    if ((float)random.NextDouble() > cluster)
                    {
                        continue;
                    }

                    float u = (wx + TerrainSize * 0.5f) / TerrainSize;
                    float v = (wz + TerrainSize * 0.5f) / TerrainSize;
                    if (data.GetSteepness(u, v) > 42f)
                    {
                        continue;
                    }

                    int proto = random.Next(specs.Length);
                    float height = Mathf.Lerp(specs[proto].MinHeight, specs[proto].MaxHeight, (float)random.NextDouble());
                    float wide = height * Mathf.Lerp(0.9f, 1.25f, (float)random.NextDouble());

                    instances.Add(new TreeInstance
                    {
                        position = new Vector3(u, 0f, v),
                        prototypeIndex = proto,
                        widthScale = wide,
                        heightScale = height,
                        rotation = (float)random.NextDouble() * Mathf.PI * 2f,
                        color = Color.white,
                        lightmapColor = Color.white
                    });
                }
            }

            data.SetTreeInstances(instances.ToArray(), true);
        }

        private static TerrainLayer MakeLayer(string assetName, string textureId, float tileSize, float smoothness)
        {
            string path = $"{VerticalSliceBuilder.Root}/Data/Terrain/{assetName}.terrainlayer";
            TerrainLayer existing = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (existing != null)
            {
                return existing;
            }

            TerrainLayer layer = new TerrainLayer
            {
                diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{GroundTextureFolder}{textureId}_1K-JPG_Color.jpg"),
                normalMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{GroundTextureFolder}{textureId}_1K-JPG_NormalGL.jpg"),
                tileSize = new Vector2(tileSize, tileSize),
                smoothness = smoothness,
                metallic = 0f,
                normalScale = 1f
            };
            AssetDatabase.CreateAsset(layer, path);
            return layer;
        }

        private static GameObject BuildWrapper(string wrapperName, string model, Material leaf, ColliderKind collider)
        {
            GameObject root = new GameObject(wrapperName);
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(ModelFolder + model + ".fbx");
            if (source == null)
            {
                Debug.LogError($"[Deforest] Missing model {ModelFolder}{model}.fbx");
                return root;
            }

            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(source, root.transform);
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(Vector3.zero, Vector3.one);
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            float scale = 1f / Mathf.Max(0.0001f, bounds.size.y);
            visual.transform.localScale = visual.transform.localScale * scale;
            visual.transform.localPosition = new Vector3(-bounds.center.x * scale, -bounds.min.y * scale, -bounds.center.z * scale);

            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] materials = renderers[i].sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    materials[m] = MapMaterial(materials[m] != null ? materials[m].name : string.Empty, leaf);
                }

                renderers[i].sharedMaterials = materials;
            }

            if (collider == ColliderKind.TrunkCapsule)
            {
                CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
                capsule.direction = 1;
                capsule.radius = 0.035f;
                capsule.height = 1f;
                capsule.center = new Vector3(0f, 0.5f, 0f);
            }
            else if (collider == ColliderKind.Box)
            {
                BoxCollider box = root.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 0.5f, 0f);
                box.size = new Vector3(bounds.size.x * scale, 1f, bounds.size.z * scale);
            }

            return root;
        }

        private static Material MapMaterial(string sourceName, Material leaf)
        {
            switch (sourceName)
            {
                case "leafsGreen":
                case "grass":
                    return leaf;
                case "leafsDark":
                    return _leafDark;
                case "woodBark":
                    return _bark;
                case "woodBarkDark":
                    return _barkDark;
                case "woodInner":
                    return _woodInner;
                case "dirt":
                    return _dirt;
                case "colorRed":
                    return _shroomRed;
                case "colorTan":
                    return _shroomTan;
                default:
                    return _rock;
            }
        }

        private static Material EnvMaterial(string name, Color color)
        {
            Material material = VerticalSliceBuilder.GetMaterial(name, color);
            if (!material.enableInstancing)
            {
                material.enableInstancing = true;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        private static Material GetSkyboxMaterial()
        {
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(SkyboxPath);
            if (existing != null)
            {
                return existing;
            }

            Shader shader = Shader.Find("Skybox/Procedural");
            if (shader == null)
            {
                Debug.LogWarning("[Deforest] Skybox/Procedural shader not found; the scene keeps the default sky.");
                return null;
            }

            Material sky = new Material(shader);
            sky.SetColor("_SkyTint", new Color(0.42f, 0.52f, 0.48f));
            sky.SetColor("_GroundColor", new Color(0.18f, 0.24f, 0.20f));
            sky.SetFloat("_Exposure", 0.85f);
            sky.SetFloat("_AtmosphereThickness", 1.3f);
            sky.SetFloat("_SunSize", 0.03f);
            AssetDatabase.CreateAsset(sky, SkyboxPath);
            return sky;
        }

        private static void ConfigureTexture(string path, TextureImporterType type)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[Deforest] Texture not found: {path}");
                return;
            }

            bool changed = false;
            if (importer.textureType != type)
            {
                importer.textureType = type;
                changed = true;
            }

            if (type == TextureImporterType.Cookie && importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
        }

        private static void MarkStatic(GameObject go)
        {
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        private static float HeightMeters(float wx, float wz)
        {
            float broad = Noise(wx, wz, 1f / 140f, 4, 11f);
            float ridge = 1f - Mathf.Abs(2f * Noise(wx, wz, 1f / 60f, 3, 37f) - 1f);
            float height = (broad - 0.5f) * 70f + ridge * 7f - 3.5f;

            float distance = Vector2.Distance(new Vector2(wx, wz), ClearingCenter);
            float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ClearingFlatRadius, ClearingBlendRadius, distance));
            height *= blend;

            float edge = Mathf.Max(Mathf.Abs(wx), Mathf.Abs(wz));
            height += Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(95f, 146f, edge)) * 32f;
            return height;
        }

        private static float Noise(float x, float z, float frequency, int octaves, float seed)
        {
            float sum = 0f;
            float amplitude = 1f;
            float norm = 0f;
            float f = frequency;
            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise(x * f + seed + 500f, z * f + seed + 500f) * amplitude;
                norm += amplitude;
                amplitude *= 0.5f;
                f *= 2f;
            }

            return sum / norm;
        }
    }
}
