using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Persists user settings via PlayerPrefs.
    /// Central point for reading/writing all settings.
    /// </summary>
    public class SettingsManager : MonoBehaviour
    {
        // Defaults
        private const float DEFAULT_SENSITIVITY = 2.0f;
        private const float DEFAULT_FOV = 90f;
        private const float DEFAULT_VOLUME = 0.7f;
        private const int DEFAULT_QUALITY = 2;
        private const float DEFAULT_CROSSHAIR_SIZE = 5f;
        private const float DEFAULT_CROSSHAIR_GAP = 3f;
        private const float DEFAULT_CROSSHAIR_THICKNESS = 1f;
        private const float DEFAULT_ACCURACY_TARGET = 70f;
        private const float DEFAULT_WALL_DISTANCE = 15f;

        // Keys
        private const string KEY_SENSITIVITY = "Settings_Sensitivity";
        private const string KEY_RAW_INPUT = "Settings_RawInput";
        private const string KEY_FOV = "Settings_FOV";
        private const string KEY_VOLUME = "Settings_Volume";
        private const string KEY_QUALITY = "Settings_Quality";
        private const string KEY_VSYNC = "Settings_VSync";
        private const string KEY_FPS_CAP = "Settings_FPSCap";
        private const string KEY_RESOLUTION_W = "Settings_ResW";
        private const string KEY_RESOLUTION_H = "Settings_ResH";
        private const string KEY_FULLSCREEN = "Settings_Fullscreen";
        private const string KEY_CROSSHAIR_SIZE = "Settings_CHSize";
        private const string KEY_CROSSHAIR_GAP = "Settings_CHGap";
        private const string KEY_CROSSHAIR_THICKNESS = "Settings_CHThickness";
        private const string KEY_CROSSHAIR_COLOR_R = "Settings_CHColorR";
        private const string KEY_CROSSHAIR_COLOR_G = "Settings_CHColorG";
        private const string KEY_CROSSHAIR_COLOR_B = "Settings_CHColorB";
        private const string KEY_CROSSHAIR_DOT = "Settings_CHDot";
        private const string KEY_SHOW_GUIDE = "Settings_ShowGuide";
        private const string KEY_SPREAD_ENABLED = "Settings_SpreadEnabled";
        private const string KEY_TRACERS_ENABLED = "Settings_TracersEnabled";
        private const string KEY_ADAPTIVE_ENABLED = "Settings_AdaptiveEnabled";
        private const string KEY_ACCURACY_TARGET = "Settings_AccuracyTarget";
        private const string KEY_ADAPTIVE_AGGRESSION = "Settings_Aggression";
        private const string KEY_WALL_DISTANCE = "Settings_WallDistance";
        private const string KEY_TIME_SCALE = "Settings_TimeScale";
        private const string KEY_AUTO_SLOWMO = "Settings_AutoSlowMo";

        #region Properties

        public float Sensitivity
        {
            get => PlayerPrefs.GetFloat(KEY_SENSITIVITY, DEFAULT_SENSITIVITY);
            set { PlayerPrefs.SetFloat(KEY_SENSITIVITY, value); PlayerPrefs.Save(); }
        }

        public bool RawInput
        {
            get => PlayerPrefs.GetInt(KEY_RAW_INPUT, 1) == 1;
            set { PlayerPrefs.SetInt(KEY_RAW_INPUT, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public float FOV
        {
            get => PlayerPrefs.GetFloat(KEY_FOV, DEFAULT_FOV);
            set { PlayerPrefs.SetFloat(KEY_FOV, value); PlayerPrefs.Save(); }
        }

        public float Volume
        {
            get => PlayerPrefs.GetFloat(KEY_VOLUME, DEFAULT_VOLUME);
            set { PlayerPrefs.SetFloat(KEY_VOLUME, value); PlayerPrefs.Save(); }
        }

        public int QualityLevel
        {
            get => PlayerPrefs.GetInt(KEY_QUALITY, DEFAULT_QUALITY);
            set { PlayerPrefs.SetInt(KEY_QUALITY, value); PlayerPrefs.Save(); }
        }

        public bool VSync
        {
            get => PlayerPrefs.GetInt(KEY_VSYNC, 0) == 1;
            set { PlayerPrefs.SetInt(KEY_VSYNC, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public int FPSCap
        {
            get => PlayerPrefs.GetInt(KEY_FPS_CAP, 300);
            set { PlayerPrefs.SetInt(KEY_FPS_CAP, value); PlayerPrefs.Save(); }
        }

        public int ResolutionWidth
        {
            get => PlayerPrefs.GetInt(KEY_RESOLUTION_W, Screen.currentResolution.width);
            set { PlayerPrefs.SetInt(KEY_RESOLUTION_W, value); PlayerPrefs.Save(); }
        }

        public int ResolutionHeight
        {
            get => PlayerPrefs.GetInt(KEY_RESOLUTION_H, Screen.currentResolution.height);
            set { PlayerPrefs.SetInt(KEY_RESOLUTION_H, value); PlayerPrefs.Save(); }
        }

        public bool Fullscreen
        {
            get => PlayerPrefs.GetInt(KEY_FULLSCREEN, 1) == 1;
            set { PlayerPrefs.SetInt(KEY_FULLSCREEN, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public float CrosshairSize
        {
            get => PlayerPrefs.GetFloat(KEY_CROSSHAIR_SIZE, DEFAULT_CROSSHAIR_SIZE);
            set { PlayerPrefs.SetFloat(KEY_CROSSHAIR_SIZE, value); PlayerPrefs.Save(); }
        }

        public float CrosshairGap
        {
            get => PlayerPrefs.GetFloat(KEY_CROSSHAIR_GAP, DEFAULT_CROSSHAIR_GAP);
            set { PlayerPrefs.SetFloat(KEY_CROSSHAIR_GAP, value); PlayerPrefs.Save(); }
        }

        public float CrosshairThickness
        {
            get => PlayerPrefs.GetFloat(KEY_CROSSHAIR_THICKNESS, DEFAULT_CROSSHAIR_THICKNESS);
            set { PlayerPrefs.SetFloat(KEY_CROSSHAIR_THICKNESS, value); PlayerPrefs.Save(); }
        }

        public Color CrosshairColor
        {
            get => new Color(
                PlayerPrefs.GetFloat(KEY_CROSSHAIR_COLOR_R, 0f),
                PlayerPrefs.GetFloat(KEY_CROSSHAIR_COLOR_G, 1f),
                PlayerPrefs.GetFloat(KEY_CROSSHAIR_COLOR_B, 0f)
            );
            set
            {
                PlayerPrefs.SetFloat(KEY_CROSSHAIR_COLOR_R, value.r);
                PlayerPrefs.SetFloat(KEY_CROSSHAIR_COLOR_G, value.g);
                PlayerPrefs.SetFloat(KEY_CROSSHAIR_COLOR_B, value.b);
                PlayerPrefs.Save();
            }
        }

        public bool CrosshairDot
        {
            get => PlayerPrefs.GetInt(KEY_CROSSHAIR_DOT, 1) == 1;
            set { PlayerPrefs.SetInt(KEY_CROSSHAIR_DOT, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public bool ShowSprayGuide
        {
            get => PlayerPrefs.GetInt(KEY_SHOW_GUIDE, 1) == 1;
            set { PlayerPrefs.SetInt(KEY_SHOW_GUIDE, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public bool SpreadEnabled
        {
            get => PlayerPrefs.GetInt(KEY_SPREAD_ENABLED, 1) == 1;
            set { PlayerPrefs.SetInt(KEY_SPREAD_ENABLED, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public bool TracersEnabled
        {
            get => PlayerPrefs.GetInt(KEY_TRACERS_ENABLED, 0) == 1;
            set { PlayerPrefs.SetInt(KEY_TRACERS_ENABLED, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public bool AdaptiveEnabled
        {
            get => PlayerPrefs.GetInt(KEY_ADAPTIVE_ENABLED, 0) == 1;
            set { PlayerPrefs.SetInt(KEY_ADAPTIVE_ENABLED, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public float AccuracyTarget
        {
            get => PlayerPrefs.GetFloat(KEY_ACCURACY_TARGET, DEFAULT_ACCURACY_TARGET);
            set { PlayerPrefs.SetFloat(KEY_ACCURACY_TARGET, value); PlayerPrefs.Save(); }
        }

        public float AdaptiveAggression
        {
            get => PlayerPrefs.GetFloat(KEY_ADAPTIVE_AGGRESSION, 1.5f);
            set { PlayerPrefs.SetFloat(KEY_ADAPTIVE_AGGRESSION, value); PlayerPrefs.Save(); }
        }

        public float WallDistance
        {
            get => PlayerPrefs.GetFloat(KEY_WALL_DISTANCE, DEFAULT_WALL_DISTANCE);
            set { PlayerPrefs.SetFloat(KEY_WALL_DISTANCE, value); PlayerPrefs.Save(); }
        }

        public float TimeScale
        {
            get => PlayerPrefs.GetFloat(KEY_TIME_SCALE, 1f);
            set { PlayerPrefs.SetFloat(KEY_TIME_SCALE, value); PlayerPrefs.Save(); }
        }

        public bool AutoSlowMo
        {
            get => PlayerPrefs.GetInt(KEY_AUTO_SLOWMO, 0) == 1;
            set { PlayerPrefs.SetInt(KEY_AUTO_SLOWMO, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        #endregion

        /// <summary>
        /// Apply all saved settings to the game systems.
        /// Called on startup and when settings change.
        /// </summary>
        public void ApplyAllSettings()
        {
            // Mouse look
            var mouseLook = FindFirstObjectByType<Player.MouseLook>();
            if (mouseLook != null)
            {
                mouseLook.Sensitivity = Sensitivity;
                mouseLook.RawInput = RawInput;
                mouseLook.FieldOfView = FOV;
            }

            // Resolution
            var resManager = FindFirstObjectByType<ResolutionManager>();
            if (resManager != null)
            {
                resManager.ApplyResolution(ResolutionWidth, ResolutionHeight, Fullscreen);
            }

            // Quality
            QualitySettings.SetQualityLevel(QualityLevel);
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            Application.targetFrameRate = FPSCap;

            // Crosshair
            var crosshair = FindFirstObjectByType<UI.CrosshairRenderer>();
            if (crosshair != null)
            {
                crosshair.Size = CrosshairSize;
                crosshair.Gap = CrosshairGap;
                crosshair.Thickness = CrosshairThickness;
                crosshair.CrosshairColor = CrosshairColor;
                crosshair.ShowDot = CrosshairDot;
            }

            // Spray guide
            var sprayGuide = FindFirstObjectByType<SprayPatternGuide>();
            if (sprayGuide != null)
                sprayGuide.ShowGuide = ShowSprayGuide;

            // Spread
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null && weaponManager.SpreadCalculator != null)
                weaponManager.SpreadCalculator.SpreadEnabled = SpreadEnabled;

            // Tracers
            var tracers = FindFirstObjectByType<FX.TracerEffect>();
            if (tracers != null)
                tracers.TracersEnabled = TracersEnabled;

            // Time
            var timeController = FindFirstObjectByType<TimeController>();
            if (timeController != null)
            {
                timeController.ManualTimeScale = TimeScale;
                timeController.AutoSlowMoEnabled = AutoSlowMo;
            }

            // Adaptive
            var adaptive = FindFirstObjectByType<AdaptiveTimeScaleController>();
            if (adaptive != null)
            {
                adaptive.AdaptiveEnabled = AdaptiveEnabled;
                adaptive.AccuracyTarget = AccuracyTarget;
                adaptive.Aggression = AdaptiveAggression;
            }

            // Wall distance
            var sceneSetup = FindFirstObjectByType<SceneSetup>();
            if (sceneSetup != null)
                sceneSetup.SetWallDistance(WallDistance);

            // Volume
            AudioListener.volume = Volume;
        }

        /// <summary>
        /// Reset all settings to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            PlayerPrefs.DeleteAll();
            ApplyAllSettings();
        }
    }
}
