using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using Valhail.World.Generation;
using Valhail.World.Settings;

namespace Valhail.Editor.World
{
    public class WorldPreviewWindow : EditorWindow
    {
        enum DisplayMode { Combined, Biome, Height }

        WorldSettings _settings;
        DisplayMode _mode = DisplayMode.Combined;
        int _resolution = 512;
        Texture2D _texture;
        Vector2 _scroll;
        double _lastGenerateMs;

        [MenuItem("Window/Valhail/World Preview")]
        public static void Open()
        {
            var w = GetWindow<WorldPreviewWindow>("World Preview");
            w.minSize = new Vector2(560f, 620f);
        }

        void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField("World Source", EditorStyles.boldLabel);
            _settings = (WorldSettings)EditorGUILayout.ObjectField("World Settings", _settings, typeof(WorldSettings), false);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
            _mode = (DisplayMode)EditorGUILayout.EnumPopup("Display Mode", _mode);
            _resolution = EditorGUILayout.IntPopup("Resolution",
                _resolution,
                new[] { "128", "256", "512", "1024" },
                new[] { 128, 256, 512, 1024 });

            using (new EditorGUI.DisabledScope(_settings == null))
            {
                if (GUILayout.Button("Regenerate", GUILayout.Height(28f)))
                    Regenerate();
            }

            if (_settings != null)
            {
                EditorGUILayout.LabelField("Seed", _settings.Seed.ToString());
                EditorGUILayout.LabelField("World Radius", $"{_settings.WorldRadius:F0} m");
            }

            if (_lastGenerateMs > 0)
                EditorGUILayout.LabelField("Last generate", $"{_lastGenerateMs:F1} ms");

            if (_texture != null)
            {
                EditorGUILayout.Space();
                var rect = GUILayoutUtility.GetRect(_resolution, _resolution, GUILayout.ExpandWidth(false));
                EditorGUI.DrawPreviewTexture(rect, _texture);
                EditorGUILayout.Space();
                if (GUILayout.Button("Save PNG..."))
                    SavePng();
            }

            EditorGUILayout.EndScrollView();
        }

        void Regenerate()
        {
            if (_settings == null) return;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            var height = new HeightField(_settings.Seed, _settings.Height, _settings.WorldRadius);
            var biome  = new BiomeMap(_settings, height);

            int res = _resolution;
            if (_texture == null || _texture.width != res || _texture.height != res)
            {
                if (_texture != null) DestroyImmediate(_texture);
                _texture = new Texture2D(res, res, TextureFormat.RGBA32, false, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                };
            }

            var pixels = new Color32[res * res];
            float radius = _settings.WorldRadius;
            float step = (radius * 2f) / res;

            for (int y = 0; y < res; y++)
            {
                float wy = -radius + (y + 0.5f) * step;
                for (int x = 0; x < res; x++)
                {
                    float wx = -radius + (x + 0.5f) * step;
                    var pos = new float2(wx, wy);

                    float h = height.SampleNormalised(pos);
                    BiomeType b = biome.GetBiome(pos);

                    Color color;
                    switch (_mode)
                    {
                        case DisplayMode.Biome:
                            color = ColorForBiome(b);
                            break;
                        case DisplayMode.Height:
                            color = new Color(h, h, h, 1f);
                            break;
                        default:
                            color = ColorForBiome(b);
                            float shade = math.lerp(0.55f, 1.15f, h);
                            color = new Color(
                                math.saturate(color.r * shade),
                                math.saturate(color.g * shade),
                                math.saturate(color.b * shade),
                                1f);
                            break;
                    }

                    pixels[y * res + x] = color;
                }
            }

            _texture.SetPixels32(pixels);
            _texture.Apply(false, false);

            sw.Stop();
            _lastGenerateMs = sw.Elapsed.TotalMilliseconds;
            Repaint();
        }

        static Color ColorForBiome(BiomeType b)
        {
            switch (b)
            {
                case BiomeType.Ocean:       return new Color(0.10f, 0.25f, 0.55f);
                case BiomeType.Meadows:     return new Color(0.42f, 0.70f, 0.30f);
                case BiomeType.BlackForest: return new Color(0.16f, 0.30f, 0.18f);
                case BiomeType.Swamp:       return new Color(0.35f, 0.32f, 0.20f);
                case BiomeType.Mountain:    return new Color(0.78f, 0.80f, 0.85f);
                case BiomeType.Plains:      return new Color(0.85f, 0.78f, 0.40f);
                case BiomeType.Mistlands:   return new Color(0.45f, 0.42f, 0.55f);
                case BiomeType.Ashlands:    return new Color(0.65f, 0.18f, 0.10f);
                case BiomeType.DeepNorth:   return new Color(0.85f, 0.92f, 0.98f);
                default:                    return Color.magenta;
            }
        }

        void SavePng()
        {
            var path = EditorUtility.SaveFilePanel("Save World Preview",
                Application.dataPath, $"world_seed{_settings.Seed}_{_mode}.png", "png");
            if (string.IsNullOrEmpty(path)) return;
            var bytes = _texture.EncodeToPNG();
            System.IO.File.WriteAllBytes(path, bytes);
            AssetDatabase.Refresh();
        }
    }
}
