using System;
using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Tracks rolling accuracy over recent sprays.
    /// Feeds data to the AdaptiveTimeScaleController.
    /// Accuracy is calculated differently depending on training mode:
    /// - Wall mode: based on distance from ideal spray pattern positions
    /// - Target mode: based on hit percentage on sphere targets
    /// </summary>
    public class AccuracyTracker : MonoBehaviour
    {
        [Header("Rolling Window")]
        [SerializeField] private int windowSize = 5; // Number of sprays to average

        private Queue<float> recentAccuracies = new Queue<float>();
        private float rollingAccuracy;

        // Current spray tracking
        private int currentSprayHits;
        private int currentSprayShots;
        private List<float> currentSprayDistances = new List<float>(); // For wall mode

        // Events
        public event Action<float> OnAccuracyUpdated; // rolling accuracy %
        public event Action<float> OnSprayCompleted;   // single spray accuracy %

        public float RollingAccuracy => rollingAccuracy;
        public int WindowSize { get => windowSize; set => windowSize = Mathf.Max(1, value); }
        public int SprayCount => recentAccuracies.Count;

        private void Start()
        {
            // Subscribe to weapon manager events
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnBulletHit += OnBulletHit;
                weaponManager.OnSprayComplete += OnSprayComplete;
            }
        }

        private void OnBulletHit(Vector3 hitPoint, bool hitTarget)
        {
            currentSprayShots++;
            if (hitTarget)
                currentSprayHits++;
        }

        /// <summary>
        /// Record a wall-mode accuracy distance for the current spray.
        /// Called by SprayPatternGuide per bullet.
        /// </summary>
        public void RecordWallAccuracyDistance(float distance)
        {
            currentSprayDistances.Add(distance);
        }

        private void OnSprayComplete()
        {
            float accuracy;

            var targetManager = FindFirstObjectByType<Targets.TargetManager>();
            if (targetManager != null && targetManager.CurrentMode != Targets.TrainingMode.WallOnly)
            {
                // Target mode: hit percentage
                accuracy = currentSprayShots > 0 ? (float)currentSprayHits / currentSprayShots * 100f : 0f;
            }
            else if (currentSprayDistances.Count > 0)
            {
                // Wall mode: convert average distance to accuracy percentage
                // Lower distance = higher accuracy; map 0-2m to 100-0%
                float avgDistance = 0f;
                foreach (float d in currentSprayDistances)
                    avgDistance += d;
                avgDistance /= currentSprayDistances.Count;

                accuracy = Mathf.Clamp01(1f - avgDistance / 2f) * 100f;
            }
            else
            {
                // Fallback: use hit percentage
                accuracy = currentSprayShots > 0 ? (float)currentSprayHits / currentSprayShots * 100f : 0f;
            }

            // Add to rolling window
            recentAccuracies.Enqueue(accuracy);
            while (recentAccuracies.Count > windowSize)
                recentAccuracies.Dequeue();

            // Calculate rolling average
            float sum = 0f;
            foreach (float a in recentAccuracies)
                sum += a;
            rollingAccuracy = sum / recentAccuracies.Count;

            OnSprayCompleted?.Invoke(accuracy);
            OnAccuracyUpdated?.Invoke(rollingAccuracy);

            // Reset current spray
            currentSprayHits = 0;
            currentSprayShots = 0;
            currentSprayDistances.Clear();
        }

        /// <summary>
        /// Reset all tracking data.
        /// </summary>
        public void ResetAll()
        {
            recentAccuracies.Clear();
            rollingAccuracy = 0f;
            currentSprayHits = 0;
            currentSprayShots = 0;
            currentSprayDistances.Clear();
        }
    }
}
