using UnityEngine;
using UnityEngine.UI;

namespace RecoilTrainer.UI
{
    /// <summary>
    /// Manages all UI panels and the HUD overlay.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static Font _cachedFont;
        public static Font DefaultFont
        {
            get
            {
                if (_cachedFont == null)
                {
                    _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_cachedFont == null)
                        _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                    if (_cachedFont == null)
                        _cachedFont = Font.CreateDynamicFontFromOSFont("Arial", 14);
                }
                return _cachedFont;
            }
        }

        private Canvas hudCanvas;
        private SettingsPanel settingsPanel;
        private CrosshairRenderer crosshairRenderer;
        private ScoreDisplay scoreDisplay;

        // HUD elements
        private Text ammoText;
        private Text weaponNameText;
        private Text timeScaleText;
        private Text accuracyBarText;
        private Text adaptiveStatusText;
        private Image accuracyBarFill;

        private void Awake()
        {
            CreateHUD();
        }

        private void Start()
        {
            // Find subsystems
            crosshairRenderer = FindFirstObjectByType<CrosshairRenderer>();
            scoreDisplay = FindFirstObjectByType<ScoreDisplay>();

            // Create settings panel if not present
            settingsPanel = FindFirstObjectByType<SettingsPanel>();
            if (settingsPanel == null)
            {
                GameObject settingsObj = new GameObject("SettingsPanel");
                settingsObj.transform.SetParent(transform);
                settingsPanel = settingsObj.AddComponent<SettingsPanel>();
            }
            settingsPanel.gameObject.SetActive(false);

            // Create score display if not present
            if (scoreDisplay == null)
            {
                GameObject scoreObj = new GameObject("ScoreDisplay");
                scoreObj.transform.SetParent(transform);
                scoreDisplay = scoreObj.AddComponent<ScoreDisplay>();
            }

            // Create crosshair if not present
            if (crosshairRenderer == null)
            {
                GameObject crosshairObj = new GameObject("Crosshair");
                crosshairObj.transform.SetParent(transform);
                crosshairRenderer = crosshairObj.AddComponent<CrosshairRenderer>();
            }

            SubscribeToEvents();

            // Apply saved settings
            var settingsManager = FindFirstObjectByType<Systems.SettingsManager>();
            if (settingsManager != null)
                settingsManager.ApplyAllSettings();
        }

        private void CreateHUD()
        {
            // Create HUD canvas
            GameObject hudObj = new GameObject("HUDCanvas");
            hudObj.transform.SetParent(transform);
            hudCanvas = hudObj.AddComponent<Canvas>();
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.sortingOrder = 50;
            hudObj.AddComponent<CanvasScaler>();

            // Ammo counter (bottom right)
            ammoText = CreateText(hudObj.transform, "AmmoText",
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-120, 40), new Vector2(200, 50),
                36, TextAnchor.MiddleRight);
            ammoText.text = "30/30";

            // Weapon name (bottom center)
            weaponNameText = CreateText(hudObj.transform, "WeaponName",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0, 40), new Vector2(300, 40),
                24, TextAnchor.MiddleCenter);
            weaponNameText.text = "AK-47";
            weaponNameText.color = new Color(0.8f, 0.8f, 0.8f);

            // Time scale indicator (top right)
            timeScaleText = CreateText(hudObj.transform, "TimeScale",
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-100, -30), new Vector2(180, 30),
                20, TextAnchor.MiddleRight);
            timeScaleText.text = "1.0x";
            timeScaleText.color = new Color(0.7f, 0.9f, 1f);

            // Adaptive status (top right, below time scale)
            adaptiveStatusText = CreateText(hudObj.transform, "AdaptiveStatus",
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-100, -55), new Vector2(180, 25),
                16, TextAnchor.MiddleRight);
            adaptiveStatusText.text = "";
            adaptiveStatusText.color = new Color(0.6f, 0.8f, 0.6f);

            // Accuracy target progress (top left)
            accuracyBarText = CreateText(hudObj.transform, "AccuracyBar",
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(120, -30), new Vector2(220, 25),
                18, TextAnchor.MiddleLeft);
            accuracyBarText.text = "";
            accuracyBarText.color = new Color(0.9f, 0.9f, 0.9f);

            // Accuracy bar background
            GameObject barBg = new GameObject("AccuracyBarBg");
            barBg.transform.SetParent(hudObj.transform);
            Image bgImg = barBg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            RectTransform bgRect = barBg.GetComponent<RectTransform>();
            bgRect.anchorMin = bgRect.anchorMax = new Vector2(0f, 1f);
            bgRect.anchoredPosition = new Vector2(120, -55);
            bgRect.sizeDelta = new Vector2(200, 8);

            // Accuracy bar fill
            GameObject barFill = new GameObject("AccuracyBarFill");
            barFill.transform.SetParent(barBg.transform);
            accuracyBarFill = barFill.AddComponent<Image>();
            accuracyBarFill.color = new Color(0.2f, 0.8f, 0.3f);
            RectTransform fillRect = barFill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(0, 1);
            fillRect.pivot = new Vector2(0, 0.5f);
            fillRect.anchoredPosition = Vector2.zero;
            fillRect.sizeDelta = new Vector2(0, 0);

            // Controls hint (bottom left)
            Text hintsText = CreateText(hudObj.transform, "ControlHints",
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(15, 100), new Vector2(300, 100),
                14, TextAnchor.LowerLeft);
            hintsText.text = "[R] Reset  [1-5] Weapons  [ESC] Settings  [Scroll] Switch";
            hintsText.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        }

        private Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            Text text = obj.AddComponent<Text>();
            text.font = DefaultFont;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            RectTransform rect = text.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            // Add shadow for readability
            Shadow shadow = obj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.8f);
            shadow.effectDistance = new Vector2(1, -1);

            return text;
        }

        private void SubscribeToEvents()
        {
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnAmmoChanged += UpdateAmmo;
                weaponManager.OnWeaponChanged += UpdateWeaponName;
            }

            var timeController = FindFirstObjectByType<Systems.TimeController>();
            if (timeController != null)
            {
                timeController.OnTimeScaleChanged += UpdateTimeScale;
            }

            var accuracyTracker = FindFirstObjectByType<Systems.AccuracyTracker>();
            if (accuracyTracker != null)
            {
                accuracyTracker.OnAccuracyUpdated += UpdateAccuracyBar;
            }

            var adaptive = FindFirstObjectByType<Systems.AdaptiveTimeScaleController>();
            if (adaptive != null)
            {
                adaptive.OnMasteredChanged += UpdateMasteredStatus;
                adaptive.OnAdaptiveScaleChanged += UpdateAdaptiveScale;
            }
        }

        private void UpdateAmmo(int current, int max)
        {
            if (ammoText != null)
                ammoText.text = $"{current}/{max}";
        }

        private void UpdateWeaponName(Weapon.WeaponData weapon)
        {
            if (weaponNameText != null && weapon != null)
                weaponNameText.text = weapon.weaponName;
        }

        private void UpdateTimeScale(float scale)
        {
            if (timeScaleText != null)
            {
                timeScaleText.text = $"{scale:F2}x";
                timeScaleText.color = scale < 0.99f
                    ? new Color(1f, 0.7f, 0.3f) // Orange when slowed
                    : new Color(0.7f, 0.9f, 1f); // Blue-white at normal
            }
        }

        private void UpdateAccuracyBar(float rollingAccuracy)
        {
            var adaptive = FindFirstObjectByType<Systems.AdaptiveTimeScaleController>();
            if (adaptive == null || !adaptive.AdaptiveEnabled) return;

            float target = adaptive.AccuracyTarget;

            if (accuracyBarText != null)
                accuracyBarText.text = $"Accuracy: {rollingAccuracy:F0}% / {target:F0}%";

            if (accuracyBarFill != null)
            {
                float fillAmount = Mathf.Clamp01(rollingAccuracy / 100f) * 200f;
                RectTransform fillRect = accuracyBarFill.rectTransform;
                fillRect.sizeDelta = new Vector2(fillAmount, 0);

                accuracyBarFill.color = rollingAccuracy >= target
                    ? new Color(0.2f, 0.9f, 0.3f)
                    : new Color(0.9f, 0.5f, 0.2f);
            }
        }

        private void UpdateMasteredStatus(bool mastered)
        {
            if (adaptiveStatusText != null)
            {
                adaptiveStatusText.text = mastered ? "MASTERED!" : "";
                adaptiveStatusText.color = mastered
                    ? new Color(1f, 0.85f, 0.1f)
                    : new Color(0.6f, 0.8f, 0.6f);
            }
        }

        private void UpdateAdaptiveScale(float scale)
        {
            if (adaptiveStatusText != null && scale < 0.99f)
            {
                adaptiveStatusText.text = $"Adaptive: {scale:F2}x";
            }
        }

        /// <summary>
        /// Show or hide the settings panel.
        /// </summary>
        public void SetSettingsPanelVisible(bool visible)
        {
            if (settingsPanel != null)
                settingsPanel.gameObject.SetActive(visible);
        }
    }
}
