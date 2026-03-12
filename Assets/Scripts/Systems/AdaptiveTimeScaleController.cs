using System;
using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Automatically adjusts Time.timeScale to help the player reach an accuracy target.
    /// 
    /// How it works:
    /// 1. Player sets a desired accuracy target (e.g., 70%)
    /// 2. Tracks rolling accuracy over recent sprays
    /// 3. Below target: timeScale decreases (slows down) in steps
    /// 4. At/above target for consecutive sprays: timeScale increases toward 1.0x
    /// 5. Sustained target accuracy at 1.0x: displays "mastered" indicator
    /// </summary>
    public class AdaptiveTimeScaleController : MonoBehaviour
    {
        [Header("Adaptive Settings")]
        [SerializeField] private bool adaptiveEnabled = false;
        [SerializeField] private float accuracyTarget = 70f; // Target accuracy percentage
        [SerializeField] private float timeScaleStep = 0.05f; // How much to adjust per evaluation
        [SerializeField] private float minTimeScale = 0.1f;
        [SerializeField] private int consecutiveSuccessRequired = 3; // Sprays at/above target before speeding up

        [Header("Aggression")]
        [Tooltip("1.0 = conservative (slow ramp), 3.0 = aggressive (fast ramp)")]
        [SerializeField] private float aggression = 1.5f;

        // State
        private float currentAdaptiveScale = 1.0f;
        private int consecutiveSuccesses;
        private bool isMastered;

        // References
        private AccuracyTracker accuracyTracker;
        private TimeController timeController;

        // Events
        public event Action<float> OnAdaptiveScaleChanged;  // new timeScale
        public event Action<bool> OnMasteredChanged;         // mastered state

        public bool AdaptiveEnabled
        {
            get => adaptiveEnabled;
            set
            {
                adaptiveEnabled = value;
                if (timeController != null)
                    timeController.SetAdaptiveOverride(adaptiveEnabled, currentAdaptiveScale);
                if (!adaptiveEnabled)
                    Reset();
            }
        }

        public float AccuracyTarget
        {
            get => accuracyTarget;
            set => accuracyTarget = Mathf.Clamp(value, 30f, 100f);
        }

        public float Aggression
        {
            get => aggression;
            set => aggression = Mathf.Clamp(value, 0.5f, 5f);
        }

        public float MinTimeScale
        {
            get => minTimeScale;
            set => minTimeScale = Mathf.Clamp(value, 0.1f, 0.5f);
        }

        public float CurrentAdaptiveScale => currentAdaptiveScale;
        public bool IsMastered => isMastered;
        public int ConsecutiveSuccesses => consecutiveSuccesses;

        private void Start()
        {
            accuracyTracker = FindFirstObjectByType<AccuracyTracker>();
            timeController = FindFirstObjectByType<TimeController>();

            if (accuracyTracker != null)
            {
                accuracyTracker.OnSprayCompleted += OnSprayCompleted;
            }
        }

        /// <summary>
        /// Called after each spray with the spray's accuracy percentage.
        /// </summary>
        private void OnSprayCompleted(float sprayAccuracy)
        {
            if (!adaptiveEnabled || timeController == null) return;

            float rollingAccuracy = accuracyTracker != null ? accuracyTracker.RollingAccuracy : sprayAccuracy;

            if (rollingAccuracy >= accuracyTarget)
            {
                // Success: player is at or above target
                consecutiveSuccesses++;

                if (consecutiveSuccesses >= consecutiveSuccessRequired)
                {
                    // Speed up (increase timeScale toward 1.0)
                    float step = timeScaleStep * aggression;
                    currentAdaptiveScale = Mathf.Min(1.0f, currentAdaptiveScale + step);
                    consecutiveSuccesses = 0; // Reset counter after adjustment

                    // Check if mastered (at full speed and hitting target)
                    if (currentAdaptiveScale >= 0.99f)
                    {
                        currentAdaptiveScale = 1.0f;
                        if (!isMastered)
                        {
                            isMastered = true;
                            OnMasteredChanged?.Invoke(true);
                        }
                    }
                }
            }
            else
            {
                // Failure: player is below target
                consecutiveSuccesses = 0;
                isMastered = false;
                OnMasteredChanged?.Invoke(false);

                // Slow down (decrease timeScale)
                float step = timeScaleStep * aggression;

                // Slow down more aggressively when far from target
                float deficit = (accuracyTarget - rollingAccuracy) / accuracyTarget;
                step *= (1f + deficit);

                currentAdaptiveScale = Mathf.Max(minTimeScale, currentAdaptiveScale - step);
            }

            // Apply to time controller
            timeController.UpdateAdaptiveScale(currentAdaptiveScale);
            OnAdaptiveScaleChanged?.Invoke(currentAdaptiveScale);
        }

        /// <summary>
        /// Reset adaptive state.
        /// </summary>
        public void Reset()
        {
            currentAdaptiveScale = 1.0f;
            consecutiveSuccesses = 0;
            isMastered = false;

            if (timeController != null)
                timeController.SetAdaptiveOverride(false, 1.0f);
        }

        private void OnDestroy()
        {
            if (accuracyTracker != null)
                accuracyTracker.OnSprayCompleted -= OnSprayCompleted;
        }
    }
}
