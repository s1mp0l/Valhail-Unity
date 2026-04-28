using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Valhail.UI;

namespace Valhail.Editor
{
    public static class UIBuilder
    {
        static readonly Color HealthColor  = Color.red;
        static readonly Color StaminaColor = new Color(1f, 0.5f, 0f, 1f);
        static readonly Color BarBg        = new Color(0.08f, 0.08f, 0.08f, 0.9f);
        static readonly Color PanelBg      = new Color(0.10f, 0.10f, 0.10f, 0.95f);

        const float CellSize = 72f;
        const float CellGap  = 4f;
        const int   HotCount = 8;
        const int   InvCols  = 6;
        const int   InvRows  = 4;

        const string HotbarSlotPath = "Assets/Sources/UI/Prefabs/Hotbar_Slot.prefab";
        const string InvSlotPath    = "Assets/Sources/UI/Prefabs/Inventory_Slot.prefab";

        [MenuItem("Valhail/Setup/Create Game UI")]
        public static void CreateGameUI()
        {
            var canvas = FindOrCreateCanvas();
            EnsureEventSystem();

            var hud = MakeStretch(canvas.transform, "HUD");
            BuildStats(hud.transform);
            BuildHotbar(hud.transform);
            BuildInventory(canvas.transform);

            EditorUtility.SetDirty(canvas);
            Selection.activeGameObject = canvas;
            Debug.Log("[UIBuilder] Done.");
        }

        // ── Canvas / EventSystem ─────────────────────────────────────────────

        static GameObject FindOrCreateCanvas()
        {
            var found = Object.FindFirstObjectByType<Canvas>();
            if (found) return found.gameObject;

            var go = new GameObject("GameCanvas");
            Undo.RegisterCreatedObjectUndo(go, "Create Canvas");
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            var cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>()) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
            Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");
        }

        // ── Stats ────────────────────────────────────────────────────────────

        static void BuildStats(Transform parent)
        {
            var root = MakeGO(parent, "PlayerStatsUI");
            AnchorBottomLeft(root.AddComponent<RectTransform>(), new Vector2(20, 20), new Vector2(260, 64));

            var comp  = root.AddComponent<PlayerStatsUI>();
            var hFill = MakeBar(root.transform, "HealthBar",  0f,  HealthColor);
            var sFill = MakeBar(root.transform, "StaminaBar", 34f, StaminaColor);

            Apply(comp, so =>
            {
                so.FindProperty("_healthFill").objectReferenceValue  = hFill;
                so.FindProperty("_staminaFill").objectReferenceValue = sFill;
            });
        }

        static Image MakeBar(Transform parent, string name, float yOff, Color color)
        {
            var bg = MakeImage(parent, name + "_BG", BarBg);
            AnchorBottomLeft(bg.rectTransform, new Vector2(0, yOff), new Vector2(260, 28));

            var fill = MakeImage(bg.transform, "Fill", color);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 1f;
            Stretch(fill.rectTransform, new Vector2(2, 2), new Vector2(-2, -2));
            return fill;
        }

        // ── Hotbar ───────────────────────────────────────────────────────────

        static void BuildHotbar(Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HotbarSlotPath);
            if (prefab == null) { Debug.LogError($"[UIBuilder] Not found: {HotbarSlotPath}"); return; }

            float totalW = HotCount * CellSize + (HotCount - 1) * CellGap;

            var root = MakeGO(parent, "HotbarUI");
            var rt = root.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0, 16);
            rt.sizeDelta = new Vector2(totalW, CellSize);

            var comp  = root.AddComponent<HotbarUI>();
            var slots = new HotbarSlotUI[HotCount];

            for (int i = 0; i < HotCount; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
                go.name = $"Slot_{i}";
                var slotRt = go.GetComponent<RectTransform>();
                slotRt.anchorMin = slotRt.anchorMax = slotRt.pivot = Vector2.zero;
                slotRt.anchoredPosition = new Vector2(i * (CellSize + CellGap), 0);
                slotRt.sizeDelta = new Vector2(CellSize, CellSize);
                slots[i] = go.GetComponent<HotbarSlotUI>();
            }

            Apply(comp, so =>
            {
                var arr = so.FindProperty("_slots");
                arr.arraySize = HotCount;
                for (int i = 0; i < HotCount; i++)
                    arr.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
            });
        }

        // ── Inventory ────────────────────────────────────────────────────────

        static void BuildInventory(Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(InvSlotPath);
            if (prefab == null) { Debug.LogError($"[UIBuilder] Not found: {InvSlotPath}"); return; }

            const float PadH   = 12f;
            const float PadV   = 12f;
            const float TitleH = 38f;

            float panelW = InvCols * CellSize + (InvCols - 1) * CellGap + 2 * PadH;
            float panelH = InvRows * CellSize + (InvRows - 1) * CellGap + 2 * PadV + TitleH;

            // Root — always active, holds InventoryUI and handles keyboard
            var root = MakeStretch(parent, "InventoryUI");
            var comp = root.AddComponent<InventoryUI>();

            // Panel — gets toggled by InventoryUI
            var panel = MakeGO(root.transform, "InventoryPanel");
            var panelRt = panel.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            panelRt.sizeDelta = new Vector2(panelW, panelH);
            panel.AddComponent<Image>().color = PanelBg;

            // Title
            var title = MakeTMP(panel.transform, "Title", "Inventory", 16);
            title.alignment = TextAlignmentOptions.Center;
            var trt = title.rectTransform;
            trt.anchorMin = new Vector2(0, 1);
            trt.anchorMax = new Vector2(1, 1);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.anchoredPosition = new Vector2(0, -10);
            trt.sizeDelta = new Vector2(0, 28);

            // Grid — GridLayoutGroup handles all slot positioning
            var grid = MakeGO(panel.transform, "Grid");
            var gridRt = grid.AddComponent<RectTransform>();
            gridRt.anchorMin = Vector2.zero;
            gridRt.anchorMax = Vector2.one;
            gridRt.offsetMin = new Vector2(PadH, PadV);
            gridRt.offsetMax = new Vector2(-PadH, -(TitleH + PadV));

            var glg = grid.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(CellSize, CellSize);
            glg.spacing = new Vector2(CellGap, CellGap);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.childAlignment = TextAnchor.UpperLeft;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = InvCols;

            int total = InvCols * InvRows;
            var slots = new ItemSlotUI[total];

            for (int i = 0; i < total; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grid.transform);
                go.name = $"InvSlot_{i}";
                slots[i] = go.GetComponent<ItemSlotUI>();
            }

            Apply(comp, so =>
            {
                so.FindProperty("_panel").objectReferenceValue = panel;
                var arr = so.FindProperty("_slots");
                arr.arraySize = total;
                for (int i = 0; i < total; i++)
                    arr.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
            });

            panel.SetActive(false);
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        static GameObject MakeGO(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        static GameObject MakeStretch(Transform parent, string name)
        {
            var go = MakeGO(parent, name);
            Stretch(go.AddComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            return go;
        }

        static Image MakeImage(Transform parent, string name, Color color)
        {
            var go = MakeGO(parent, name);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        static TMP_Text MakeTMP(Transform parent, string name, string text, float size)
        {
            var go = MakeGO(parent, name);
            go.AddComponent<RectTransform>();
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = Color.white;
            return tmp;
        }

        static void Stretch(RectTransform rt, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        static void AnchorBottomLeft(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        static void Apply(Object target, System.Action<SerializedObject> action)
        {
            var so = new SerializedObject(target);
            action(so);
            so.ApplyModifiedProperties();
        }
    }
}
