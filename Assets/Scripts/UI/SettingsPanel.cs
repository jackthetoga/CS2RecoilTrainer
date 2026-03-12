using UnityEngine;
using UnityEngine.UI;

namespace RecoilTrainer.UI
{
    /// <summary>
    /// Full settings panel with tabs: Weapons, Training, Video, Controls.
    /// Built programmatically with Unity UI.
    /// </summary>
    public class SettingsPanel : MonoBehaviour
    {
        private Canvas canvas;
        private GameObject panelRoot;
        private GameObject[] tabContents;
        private Button[] tabButtons;
        private int activeTab;

        // Settings references
        private Systems.SettingsManager settings;

        private void Awake()
        {
            settings = FindFirstObjectByType<Systems.SettingsManager>();
            BuildUI();
        }

        private void OnEnable()
        {
            RefreshValues();
        }

        private void BuildUI()
        {
            // Canvas setup
            canvas = gameObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 200;
            }
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();

            // Dark overlay background
            GameObject overlay = CreatePanel("Overlay", transform, Color.clear);
            Image overlayImg = overlay.GetComponent<Image>();
            overlayImg.color = new Color(0, 0, 0, 0.7f);
            RectTransform overlayRect = overlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;

            // Main panel (centered, 700x500)
            panelRoot = CreatePanel("MainPanel", overlay.transform, new Color(0.12f, 0.12f, 0.14f));
            RectTransform panelRect = panelRoot.GetComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(700, 500);
            panelRect.anchoredPosition = Vector2.zero;

            // Title
            CreateLabel(panelRoot.transform, "CS2 Recoil Trainer - Settings",
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0, -15), new Vector2(-20, 30),
                22, TextAnchor.MiddleCenter, Color.white);

            // Tab buttons
            string[] tabNames = { "Weapons", "Training", "Video", "Controls" };
            tabButtons = new Button[tabNames.Length];
            tabContents = new GameObject[tabNames.Length];

            float tabWidth = 700f / tabNames.Length;
            for (int i = 0; i < tabNames.Length; i++)
            {
                int tabIndex = i;
                GameObject tabBtn = CreateButton(panelRoot.transform, tabNames[i],
                    new Vector2(0, 1), new Vector2(0, 1),
                    new Vector2(tabWidth * i + tabWidth * 0.5f, -55),
                    new Vector2(tabWidth - 4, 30));
                tabButtons[i] = tabBtn.GetComponent<Button>();
                tabButtons[i].onClick.AddListener(() => SwitchTab(tabIndex));
            }

            // Tab content areas
            for (int i = 0; i < tabNames.Length; i++)
            {
                GameObject content = CreatePanel($"Tab_{tabNames[i]}", panelRoot.transform, Color.clear);
                RectTransform contentRect = content.GetComponent<RectTransform>();
                contentRect.anchorMin = new Vector2(0, 0);
                contentRect.anchorMax = new Vector2(1, 1);
                contentRect.offsetMin = new Vector2(15, 15);
                contentRect.offsetMax = new Vector2(-15, -80);
                tabContents[i] = content;
            }

            BuildWeaponsTab(tabContents[0].transform);
            BuildTrainingTab(tabContents[1].transform);
            BuildVideoTab(tabContents[2].transform);
            BuildControlsTab(tabContents[3].transform);

            SwitchTab(0);
        }

        private void BuildWeaponsTab(Transform parent)
        {
            float y = 0;

            CreateLabel(parent, "Select Weapon:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 30), 18, TextAnchor.MiddleLeft, Color.white);
            y -= 40;

            string[] weapons = { "AK-47", "M4A4", "M4A1-S", "MAC-10", "MP9" };
            string[] weaponIds = { "weapon_ak47", "weapon_m4a4", "weapon_m4a1s", "weapon_mac10", "weapon_mp9" };

            for (int i = 0; i < weapons.Length; i++)
            {
                int index = i;
                GameObject btn = CreateButton(parent, weapons[i],
                    new Vector2(0, 1), new Vector2(0, 1),
                    new Vector2(80, y - 5),
                    new Vector2(150, 35));
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    var wm = FindFirstObjectByType<Weapon.WeaponManager>();
                    if (wm != null) wm.SwitchWeapon(index);
                });
                y -= 45;
            }

            y -= 20;
            CreateLabel(parent, "Weapon Stats:", Vector2.up, Vector2.one,
                new Vector2(250, 0), new Vector2(-250, 30), 18, TextAnchor.MiddleLeft, new Color(0.7f, 0.8f, 1f));
        }

        private void BuildTrainingTab(Transform parent)
        {
            float y = 0;

            // Slow-mo slider
            CreateLabel(parent, "Time Scale:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 0.1f, 1.0f, 1.0f, (val) =>
            {
                if (settings != null) settings.TimeScale = val;
                var tc = FindFirstObjectByType<Systems.TimeController>();
                if (tc != null) tc.ManualTimeScale = val;
            });
            y -= 40;

            // Auto slow-mo toggle
            CreateToggle(parent, "Auto Slow-Mo on Fire", new Vector2(0, y), false, (val) =>
            {
                if (settings != null) settings.AutoSlowMo = val;
                var tc = FindFirstObjectByType<Systems.TimeController>();
                if (tc != null) tc.AutoSlowMoEnabled = val;
            });
            y -= 35;

            // Adaptive timescale section
            CreateLabel(parent, "--- Adaptive Timescale ---", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, new Color(0.7f, 0.8f, 1f));
            y -= 30;

            CreateToggle(parent, "Enable Adaptive Mode", new Vector2(0, y), false, (val) =>
            {
                if (settings != null) settings.AdaptiveEnabled = val;
                var atc = FindFirstObjectByType<Systems.AdaptiveTimeScaleController>();
                if (atc != null) atc.AdaptiveEnabled = val;
            });
            y -= 35;

            CreateLabel(parent, "Accuracy Target %:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 30f, 100f, 70f, (val) =>
            {
                if (settings != null) settings.AccuracyTarget = val;
                var atc = FindFirstObjectByType<Systems.AdaptiveTimeScaleController>();
                if (atc != null) atc.AccuracyTarget = val;
            });
            y -= 40;

            CreateLabel(parent, "Aggression:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 0.5f, 5f, 1.5f, (val) =>
            {
                if (settings != null) settings.AdaptiveAggression = val;
                var atc = FindFirstObjectByType<Systems.AdaptiveTimeScaleController>();
                if (atc != null) atc.Aggression = val;
            });
            y -= 45;

            // Target mode section (right column)
            float rx = 350;
            float ry = 0;
            CreateLabel(parent, "--- Target Mode ---", Vector2.up, Vector2.one,
                new Vector2(rx, ry), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, new Color(0.7f, 0.8f, 1f));
            ry -= 35;

            string[] modes = { "Wall Only", "Static Spheres", "Spray Transfer", "Tracking", "Reactivity" };
            for (int i = 0; i < modes.Length; i++)
            {
                int modeIndex = i;
                GameObject btn = CreateButton(parent, modes[i],
                    new Vector2(0, 1), new Vector2(0, 1),
                    new Vector2(rx + 70, ry),
                    new Vector2(130, 28));
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    var tm = FindFirstObjectByType<Targets.TargetManager>();
                    if (tm != null) tm.SetTrainingMode((Targets.TrainingMode)modeIndex);
                });
                ry -= 35;
            }

            // Toggles
            ry -= 10;
            CreateToggle(parent, "Show Spray Guide", new Vector2(rx, ry), true, (val) =>
            {
                if (settings != null) settings.ShowSprayGuide = val;
                var sg = FindFirstObjectByType<Systems.SprayPatternGuide>();
                if (sg != null) sg.ShowGuide = val;
            });
            ry -= 30;

            CreateToggle(parent, "Enable Spread", new Vector2(rx, ry), true, (val) =>
            {
                if (settings != null) settings.SpreadEnabled = val;
                var wm = FindFirstObjectByType<Weapon.WeaponManager>();
                if (wm != null && wm.SpreadCalculator != null) wm.SpreadCalculator.SpreadEnabled = val;
            });
            ry -= 30;

            CreateToggle(parent, "Show Tracers", new Vector2(rx, ry), false, (val) =>
            {
                if (settings != null) settings.TracersEnabled = val;
                var te = FindFirstObjectByType<FX.TracerEffect>();
                if (te != null) te.TracersEnabled = val;
            });
        }

        private void BuildVideoTab(Transform parent)
        {
            float y = 0;

            // Resolution
            CreateLabel(parent, "Resolution:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 35;

            for (int i = 0; i < Systems.ResolutionManager.CommonResolutions.Length; i++)
            {
                var res = Systems.ResolutionManager.CommonResolutions[i];
                int w = res.x, h = res.y;
                string label = Systems.ResolutionManager.FormatResolution(res);

                // Two columns
                float xPos = (i % 2) * 200;
                if (i % 2 == 0 && i > 0) y -= 32;

                GameObject btn = CreateButton(parent, label,
                    new Vector2(0, 1), new Vector2(0, 1),
                    new Vector2(xPos + 90, y),
                    new Vector2(180, 28));
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (settings != null)
                    {
                        settings.ResolutionWidth = w;
                        settings.ResolutionHeight = h;
                    }
                    var rm = FindFirstObjectByType<Systems.ResolutionManager>();
                    if (rm != null) rm.ApplyResolution(w, h, settings?.Fullscreen ?? true);
                });
            }
            y -= 45;

            // Fullscreen toggle
            CreateToggle(parent, "Fullscreen", new Vector2(0, y), true, (val) =>
            {
                if (settings != null) settings.Fullscreen = val;
                var rm = FindFirstObjectByType<Systems.ResolutionManager>();
                if (rm != null) rm.ApplyResolution(settings.ResolutionWidth, settings.ResolutionHeight, val);
            });
            y -= 35;

            // FOV
            CreateLabel(parent, "FOV:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 60f, 120f, 90f, (val) =>
            {
                if (settings != null) settings.FOV = val;
                var ml = FindFirstObjectByType<Player.MouseLook>();
                if (ml != null) ml.FieldOfView = val;
            });
            y -= 40;

            // Quality
            CreateLabel(parent, "Quality:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 35;
            string[] qualities = { "Low", "Medium", "High" };
            for (int i = 0; i < qualities.Length; i++)
            {
                int level = i;
                GameObject btn = CreateButton(parent, qualities[i],
                    new Vector2(0, 1), new Vector2(0, 1),
                    new Vector2(i * 80 + 45, y),
                    new Vector2(70, 28));
                btn.GetComponent<Button>().onClick.AddListener(() =>
                {
                    QualitySettings.SetQualityLevel(level);
                    if (settings != null) settings.QualityLevel = level;
                });
            }
            y -= 40;

            // VSync
            CreateToggle(parent, "VSync", new Vector2(0, y), false, (val) =>
            {
                QualitySettings.vSyncCount = val ? 1 : 0;
                if (settings != null) settings.VSync = val;
            });
            y -= 35;

            // FPS Cap
            CreateLabel(parent, "FPS Cap:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 60f, 500f, 300f, (val) =>
            {
                int cap = Mathf.RoundToInt(val);
                Application.targetFrameRate = cap;
                if (settings != null) settings.FPSCap = cap;
            });
        }

        private void BuildControlsTab(Transform parent)
        {
            float y = 0;

            // Sensitivity
            CreateLabel(parent, "Mouse Sensitivity:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 0.1f, 10f, 2f, (val) =>
            {
                if (settings != null) settings.Sensitivity = val;
                var ml = FindFirstObjectByType<Player.MouseLook>();
                if (ml != null) ml.Sensitivity = val;
            });
            y -= 40;

            // Raw input toggle
            CreateToggle(parent, "Raw Input", new Vector2(0, y), true, (val) =>
            {
                if (settings != null) settings.RawInput = val;
                var ml = FindFirstObjectByType<Player.MouseLook>();
                if (ml != null) ml.RawInput = val;
            });
            y -= 40;

            // Crosshair section
            CreateLabel(parent, "--- Crosshair ---", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, new Color(0.7f, 0.8f, 1f));
            y -= 35;

            CreateLabel(parent, "Size:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 1f, 20f, 5f, (val) =>
            {
                if (settings != null) settings.CrosshairSize = val;
                var ch = FindFirstObjectByType<CrosshairRenderer>();
                if (ch != null) ch.Size = val;
            });
            y -= 40;

            CreateLabel(parent, "Gap:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 0f, 15f, 3f, (val) =>
            {
                if (settings != null) settings.CrosshairGap = val;
                var ch = FindFirstObjectByType<CrosshairRenderer>();
                if (ch != null) ch.Gap = val;
            });
            y -= 40;

            CreateLabel(parent, "Thickness:", Vector2.up, Vector2.one,
                new Vector2(0, y), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            y -= 30;
            CreateSlider(parent, new Vector2(0, y), 0.5f, 5f, 1f, (val) =>
            {
                if (settings != null) settings.CrosshairThickness = val;
                var ch = FindFirstObjectByType<CrosshairRenderer>();
                if (ch != null) ch.Thickness = val;
            });
            y -= 40;

            // Crosshair dot toggle
            CreateToggle(parent, "Show Dot", new Vector2(0, y), true, (val) =>
            {
                if (settings != null) settings.CrosshairDot = val;
                var ch = FindFirstObjectByType<CrosshairRenderer>();
                if (ch != null) ch.ShowDot = val;
            });
            y -= 35;

            // Volume
            CreateLabel(parent, "Volume:", Vector2.up, Vector2.one,
                new Vector2(350, 0), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            CreateSlider(parent, new Vector2(350, -30), 0f, 1f, 0.7f, (val) =>
            {
                AudioListener.volume = val;
                if (settings != null) settings.Volume = val;
            });

            // Wall distance
            CreateLabel(parent, "Wall Distance:", Vector2.up, Vector2.one,
                new Vector2(350, -80), new Vector2(0, 25), 16, TextAnchor.MiddleLeft, Color.white);
            CreateSlider(parent, new Vector2(350, -110), 5f, 30f, 15f, (val) =>
            {
                if (settings != null) settings.WallDistance = val;
                var ss = FindFirstObjectByType<Systems.SceneSetup>();
                if (ss != null) ss.SetWallDistance(val);
            });
        }

        private void SwitchTab(int index)
        {
            activeTab = index;
            for (int i = 0; i < tabContents.Length; i++)
            {
                if (tabContents[i] != null)
                    tabContents[i].SetActive(i == index);

                if (tabButtons[i] != null)
                {
                    var colors = tabButtons[i].colors;
                    colors.normalColor = i == index ? new Color(0.25f, 0.35f, 0.5f) : new Color(0.18f, 0.18f, 0.2f);
                    tabButtons[i].colors = colors;
                }
            }
        }

        private void RefreshValues()
        {
            // Re-read settings when panel opens
            // Sliders and toggles would need references to update;
            // for simplicity, rebuilding is handled by initial values
        }

        #region UI Helper Methods

        private GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            Image img = panel.AddComponent<Image>();
            img.color = color;
            return panel;
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color)
        {
            GameObject obj = new GameObject("Label");
            obj.transform.SetParent(parent);
            Text t = obj.AddComponent<Text>();
            t.font = UIManager.DefaultFont;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = alignment;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;

            RectTransform rect = t.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            return t;
        }

        private GameObject CreateButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size)
        {
            GameObject btnObj = new GameObject($"Btn_{label}");
            btnObj.transform.SetParent(parent);

            Image img = btnObj.AddComponent<Image>();
            img.color = new Color(0.22f, 0.22f, 0.26f);

            Button btn = btnObj.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = new Color(0.22f, 0.22f, 0.26f);
            colors.highlightedColor = new Color(0.3f, 0.35f, 0.45f);
            colors.pressedColor = new Color(0.15f, 0.15f, 0.18f);
            btn.colors = colors;

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            // Button text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            Text text = textObj.AddComponent<Text>();
            text.font = UIManager.DefaultFont;
            text.text = label;
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            RectTransform textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return btnObj;
        }

        private Slider CreateSlider(Transform parent, Vector2 position, float min, float max, float defaultVal,
            UnityEngine.Events.UnityAction<float> onChange)
        {
            // Container
            GameObject sliderObj = new GameObject("Slider");
            sliderObj.transform.SetParent(parent);
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0, 1);
            sliderRect.anchoredPosition = position + new Vector2(150, 0);
            sliderRect.sizeDelta = new Vector2(200, 20);

            // Background
            GameObject bg = CreatePanel("Background", sliderObj.transform, new Color(0.15f, 0.15f, 0.18f));
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // Fill area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0, 0.25f);
            fillAreaRect.anchorMax = new Vector2(1, 0.75f);
            fillAreaRect.offsetMin = new Vector2(5, 0);
            fillAreaRect.offsetMax = new Vector2(-5, 0);

            GameObject fill = CreatePanel("Fill", fillArea.transform, new Color(0.3f, 0.5f, 0.8f));
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0, 1);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            // Handle
            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderObj.transform);
            RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.offsetMin = new Vector2(10, 0);
            handleAreaRect.offsetMax = new Vector2(-10, 0);

            GameObject handle = CreatePanel("Handle", handleArea.transform, new Color(0.7f, 0.7f, 0.75f));
            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(16, 0);
            handleRect.anchorMin = new Vector2(0, 0);
            handleRect.anchorMax = new Vector2(0, 1);

            // Slider component
            Slider slider = sliderObj.AddComponent<Slider>();
            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultVal;
            slider.wholeNumbers = false;

            // Value label
            Text valueText = CreateLabel(parent, defaultVal.ToString("F1"),
                new Vector2(0, 1), new Vector2(0, 1),
                position + new Vector2(360, 0), new Vector2(60, 20),
                14, TextAnchor.MiddleLeft, new Color(0.8f, 0.8f, 0.8f));

            slider.onValueChanged.AddListener((val) =>
            {
                if (valueText != null)
                    valueText.text = val.ToString("F1");
                onChange?.Invoke(val);
            });

            return slider;
        }

        private Toggle CreateToggle(Transform parent, string label, Vector2 position, bool defaultVal,
            UnityEngine.Events.UnityAction<bool> onChange)
        {
            GameObject toggleObj = new GameObject($"Toggle_{label}");
            toggleObj.transform.SetParent(parent);
            RectTransform toggleRect = toggleObj.AddComponent<RectTransform>();
            toggleRect.anchorMin = toggleRect.anchorMax = new Vector2(0, 1);
            toggleRect.anchoredPosition = position;
            toggleRect.sizeDelta = new Vector2(300, 25);

            // Background
            GameObject bg = CreatePanel("Background", toggleObj.transform, new Color(0.2f, 0.2f, 0.24f));
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = bgRect.anchorMax = new Vector2(0, 0.5f);
            bgRect.anchoredPosition = new Vector2(10, 0);
            bgRect.sizeDelta = new Vector2(20, 20);

            // Checkmark
            GameObject checkmark = CreatePanel("Checkmark", bg.transform, new Color(0.3f, 0.7f, 0.3f));
            RectTransform checkRect = checkmark.GetComponent<RectTransform>();
            checkRect.anchorMin = new Vector2(0.15f, 0.15f);
            checkRect.anchorMax = new Vector2(0.85f, 0.85f);
            checkRect.offsetMin = Vector2.zero;
            checkRect.offsetMax = Vector2.zero;

            // Label
            Text labelText = CreateLabel(toggleObj.transform, label,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(30, 0), Vector2.zero,
                15, TextAnchor.MiddleLeft, new Color(0.85f, 0.85f, 0.85f));
            RectTransform labelRect = labelText.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(30, 0);
            labelRect.offsetMax = Vector2.zero;

            // Toggle component
            Toggle toggle = toggleObj.AddComponent<Toggle>();
            toggle.targetGraphic = bg.GetComponent<Image>();
            toggle.graphic = checkmark.GetComponent<Image>();
            toggle.isOn = defaultVal;

            toggle.onValueChanged.AddListener((val) => onChange?.Invoke(val));

            return toggle;
        }

        #endregion
    }
}
