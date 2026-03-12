using System;
using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.Targets
{
    /// <summary>
    /// Training mode types for target practice.
    /// </summary>
    public enum TrainingMode
    {
        WallOnly,       // No targets, spray at wall
        StaticTargets,  // Stationary spheres
        SprayTransfer,  // Multiple stationary spheres, flick between them
        Tracking,       // Single moving sphere, hold spray on it
        Reactivity      // Sphere appears, spray it down before it vanishes
    }

    /// <summary>
    /// High-level manager for all target-related functionality.
    /// Configures training modes, target properties, and tracks hits.
    /// </summary>
    public class TargetManager : MonoBehaviour
    {
        [Header("Training Mode")]
        [SerializeField] private TrainingMode currentMode = TrainingMode.WallOnly;

        [Header("Target Settings")]
        [SerializeField] private int targetCount = 3;
        [SerializeField] private float targetSize = 0.3f;
        [SerializeField] private float targetSpeed = 3f;
        [SerializeField] private float targetMoveRange = 3f;
        [SerializeField] private float reactivityTimeout = 3f; // Seconds before target vanishes

        [Header("References")]
        [SerializeField] private TargetSpawner spawner;

        // Stats tracking
        private int totalShots;
        private int totalHits;
        private int targetsKilled;
        private float sessionStartTime;

        // Events
        public event Action<int, int> OnHitStatsChanged; // hits, total
        public event Action<SphereTarget, Vector3> OnTargetHit;
        public event Action<int> OnTargetsKilled;

        public TrainingMode CurrentMode => currentMode;
        public int TotalShots => totalShots;
        public int TotalHits => totalHits;
        public int TargetsKilled => targetsKilled;
        public float HitPercentage => totalShots > 0 ? (float)totalHits / totalShots * 100f : 0f;

        public int TargetCount { get => targetCount; set => targetCount = value; }
        public float TargetSize { get => targetSize; set => targetSize = value; }
        public float TargetSpeed { get => targetSpeed; set => targetSpeed = value; }
        public float TargetMoveRange { get => targetMoveRange; set => targetMoveRange = value; }

        private void Awake()
        {
            if (spawner == null)
            {
                spawner = GetComponent<TargetSpawner>();
                if (spawner == null)
                    spawner = gameObject.AddComponent<TargetSpawner>();
            }
        }

        private void Start()
        {
            // Subscribe to weapon manager events
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnBulletHit += OnBulletHit;
            }

            sessionStartTime = Time.time;
        }

        private void OnBulletHit(Vector3 hitPoint, bool hitTarget)
        {
            totalShots++;
            if (hitTarget)
            {
                totalHits++;
            }
            OnHitStatsChanged?.Invoke(totalHits, totalShots);
        }

        /// <summary>
        /// Set the training mode and spawn appropriate targets.
        /// </summary>
        public void SetTrainingMode(TrainingMode mode)
        {
            currentMode = mode;
            ClearTargets();
            ResetStats();

            switch (mode)
            {
                case TrainingMode.WallOnly:
                    // No targets needed
                    break;

                case TrainingMode.StaticTargets:
                    SpawnStaticTargets();
                    break;

                case TrainingMode.SprayTransfer:
                    SpawnSprayTransferTargets();
                    break;

                case TrainingMode.Tracking:
                    SpawnTrackingTarget();
                    break;

                case TrainingMode.Reactivity:
                    SpawnReactivityTargets();
                    break;
            }
        }

        private void SpawnStaticTargets()
        {
            for (int i = 0; i < targetCount; i++)
            {
                var target = spawner.SpawnTarget(
                    TargetMovementType.Static,
                    0f,
                    0f,
                    targetSize
                );
                SubscribeTarget(target);
            }
        }

        private void SpawnSprayTransferTargets()
        {
            // Spawn targets in a horizontal line for spray transfer practice
            int count = Mathf.Max(2, targetCount);
            float spacing = 4f / count;

            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * spacing;
                Vector3 pos = new Vector3(x, 1.6f, spawner.GetRandomSpawnPosition().z);

                var target = spawner.SpawnTargetAt(
                    pos,
                    TargetMovementType.Static,
                    0f,
                    0f,
                    targetSize
                );
                SubscribeTarget(target);
            }
        }

        private void SpawnTrackingTarget()
        {
            // Single moving target
            var target = spawner.SpawnTarget(
                TargetMovementType.Strafing,
                targetSpeed,
                targetMoveRange,
                targetSize
            );
            SubscribeTarget(target);
        }

        private void SpawnReactivityTargets()
        {
            // Spawn erratic targets that move randomly
            for (int i = 0; i < targetCount; i++)
            {
                var target = spawner.SpawnTarget(
                    TargetMovementType.Erratic,
                    targetSpeed * 1.5f,
                    targetMoveRange,
                    targetSize
                );
                SubscribeTarget(target);
            }
        }

        private void SubscribeTarget(SphereTarget target)
        {
            target.OnTargetHit += HandleTargetHit;
            target.OnDestroyed += HandleTargetDestroyed;
        }

        private void HandleTargetHit(SphereTarget target, Vector3 hitPoint)
        {
            OnTargetHit?.Invoke(target, hitPoint);
        }

        private void HandleTargetDestroyed(SphereTarget target)
        {
            targetsKilled++;
            OnTargetsKilled?.Invoke(targetsKilled);
        }

        /// <summary>
        /// Clear all targets.
        /// </summary>
        public void ClearTargets()
        {
            if (spawner != null)
                spawner.ClearAllTargets();
        }

        /// <summary>
        /// Reset hit tracking stats.
        /// </summary>
        public void ResetStats()
        {
            totalShots = 0;
            totalHits = 0;
            targetsKilled = 0;
            sessionStartTime = Time.time;
        }

        /// <summary>
        /// Get the accuracy for the current spray (used by adaptive timescale).
        /// </summary>
        public float GetCurrentAccuracy()
        {
            if (currentMode == TrainingMode.WallOnly)
            {
                // For wall mode, accuracy is calculated by SprayPatternGuide
                return -1f;
            }
            return HitPercentage;
        }
    }
}
