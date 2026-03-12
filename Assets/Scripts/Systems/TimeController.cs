using System;
using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Manages Time.timeScale for slow-motion effects.
    /// Supports manual slider control and auto-slowmo on fire.
    /// Can be overridden by AdaptiveTimeScaleController.
    /// </summary>
    public class TimeController : MonoBehaviour
    {
        [Header("Manual Control")]
        [SerializeField] private float manualTimeScale = 1.0f;
        [SerializeField] private float minTimeScale = 0.1f;
        [SerializeField] private float maxTimeScale = 1.0f;

        [Header("Auto Slow-Mo")]
        [SerializeField] private bool autoSlowMoEnabled = false;
        [SerializeField] private float autoSlowMoScale = 0.3f;
        [SerializeField] private float slowMoTransitionSpeed = 5f;

        private float currentTimeScale = 1.0f;
        private float targetTimeScale = 1.0f;
        private bool isAdaptiveOverride = false;
        private float adaptiveTimeScale = 1.0f;
        private float defaultFixedDeltaTime;

        // Events
        public event Action<float> OnTimeScaleChanged;

        public float CurrentTimeScale => currentTimeScale;
        public float ManualTimeScale
        {
            get => manualTimeScale;
            set
            {
                manualTimeScale = Mathf.Clamp(value, minTimeScale, maxTimeScale);
                if (!isAdaptiveOverride)
                    UpdateTargetTimeScale();
            }
        }
        public bool AutoSlowMoEnabled
        {
            get => autoSlowMoEnabled;
            set => autoSlowMoEnabled = value;
        }
        public float AutoSlowMoScale
        {
            get => autoSlowMoScale;
            set => autoSlowMoScale = Mathf.Clamp(value, minTimeScale, maxTimeScale);
        }
        public bool IsAdaptiveOverride => isAdaptiveOverride;

        private void Awake()
        {
            defaultFixedDeltaTime = Time.fixedDeltaTime;
        }

        private void Update()
        {
            // Check auto slow-mo
            if (autoSlowMoEnabled && !isAdaptiveOverride)
            {
                var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
                if (weaponManager != null && weaponManager.IsFiring)
                {
                    targetTimeScale = autoSlowMoScale;
                }
                else
                {
                    targetTimeScale = manualTimeScale;
                }
            }

            // Smoothly transition to target time scale
            if (Mathf.Abs(currentTimeScale - targetTimeScale) > 0.001f)
            {
                currentTimeScale = Mathf.Lerp(currentTimeScale, targetTimeScale,
                    Time.unscaledDeltaTime * slowMoTransitionSpeed);
                ApplyTimeScale();
            }
        }

        /// <summary>
        /// Set adaptive override (called by AdaptiveTimeScaleController).
        /// </summary>
        public void SetAdaptiveOverride(bool enabled, float scale)
        {
            isAdaptiveOverride = enabled;
            adaptiveTimeScale = Mathf.Clamp(scale, minTimeScale, maxTimeScale);

            if (enabled)
            {
                targetTimeScale = adaptiveTimeScale;
            }
            else
            {
                UpdateTargetTimeScale();
            }
        }

        /// <summary>
        /// Update the adaptive time scale value (while override is active).
        /// </summary>
        public void UpdateAdaptiveScale(float scale)
        {
            adaptiveTimeScale = Mathf.Clamp(scale, minTimeScale, maxTimeScale);
            if (isAdaptiveOverride)
            {
                targetTimeScale = adaptiveTimeScale;
            }
        }

        private void UpdateTargetTimeScale()
        {
            targetTimeScale = manualTimeScale;
        }

        private void ApplyTimeScale()
        {
            Time.timeScale = currentTimeScale;
            // Adjust fixedDeltaTime proportionally for physics consistency
            Time.fixedDeltaTime = defaultFixedDeltaTime * currentTimeScale;

            OnTimeScaleChanged?.Invoke(currentTimeScale);
        }

        /// <summary>
        /// Immediately set time scale without transition.
        /// </summary>
        public void SetTimeScaleImmediate(float scale)
        {
            currentTimeScale = Mathf.Clamp(scale, minTimeScale, maxTimeScale);
            targetTimeScale = currentTimeScale;
            ApplyTimeScale();
        }

        /// <summary>
        /// Reset to normal time.
        /// </summary>
        public void ResetTimeScale()
        {
            isAdaptiveOverride = false;
            manualTimeScale = 1.0f;
            targetTimeScale = 1.0f;
            currentTimeScale = 1.0f;
            ApplyTimeScale();
        }
    }
}
