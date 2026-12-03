using System.IO;
using UnityEditor;
using UnityEngine;

namespace DeforestTheForest.EditorTools
{
    internal static class UiSkinBuilder
    {
        public const string RoundedPath = VerticalSliceBuilder.Root + "/Art/UI/UiPanelRounded.png";
        public const string ScrimPath = VerticalSliceBuilder.Root + "/Art/UI/UiLeftScrim.png";

        public static void Ensure()
        {
            string roundedAbsolute = Absolute(RoundedPath);
            string scrimAbsolute = Absolute(ScrimPath);
            Directory.CreateDirectory(Path.GetDirectoryName(roundedAbsolute) ?? Application.dataPath);
            File.WriteAllBytes(roundedAbsolute, RoundedPng(96, 28));
            File.WriteAllBytes(scrimAbsolute, ScrimPng(256, 8));
            AssetDatabase.ImportAsset(RoundedPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(ScrimPath, ImportAssetOptions.ForceUpdate);
            ConfigureSprite(RoundedPath, new Vector4(28f, 28f, 28f, 28f));
            ConfigureSprite(ScrimPath, Vector4.zero);
        }

        private static string Absolute(string assetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
        }

        public static Sprite Rounded()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(RoundedPath);
        }

        public static Sprite Scrim()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(ScrimPath);
        }

        private static void ConfigureSprite(string path, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
        }

        private static byte[] RoundedPng(int size, int radius)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = radius;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float dx = px < r ? r - px : (px > size - r ? px - (size - r) : 0f);
                    float dy = py < r ? r - py : (py > size - r ? py - (size - r) : 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - r;
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);
            return png;
        }

        private static byte[] ScrimPng(int width, int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float t = x / (float)(width - 1);
                    float alpha = Mathf.SmoothStep(1f, 0f, t);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);
            return png;
        }
    }
}
