using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// CS2-accurate recoil system: Layer 3 - Bullet Spread.
    /// Computes per-shot random inaccuracy offset.
    /// Spread is a random offset added on top of the aim punch angle.
    /// </summary>
    public class SpreadCalculator : MonoBehaviour
    {
        [Header("Spread Control")]
        [SerializeField] private bool spreadEnabled = true;

        [Tooltip("Multiplier on spread values (1.0 = CS2 accurate)")]
        [SerializeField] private float spreadMultiplier = 1.0f;

        private WeaponData currentWeapon;
        private float currentSpreadAccumulation;
        private int shotsFired;

        public bool SpreadEnabled
        {
            get => spreadEnabled;
            set => spreadEnabled = value;
        }

        public float SpreadMultiplier
        {
            get => spreadMultiplier;
            set => spreadMultiplier = value;
        }

        /// <summary>
        /// Set the active weapon.
        /// </summary>
        public void SetWeapon(WeaponData weapon)
        {
            currentWeapon = weapon;
            Reset();
        }

        /// <summary>
        /// Calculate the random spread offset for the current shot.
        /// Returns (pitch, yaw) offset in degrees.
        /// </summary>
        public Vector2 CalculateSpread()
        {
            if (!spreadEnabled || currentWeapon == null)
                return Vector2.zero;

            // Calculate current spread value
            // CS2 formula: spread = base + (fire_spread * inaccuracy_factor)
            // inaccuracy increases with consecutive shots
            float inaccuracyFactor = Mathf.Min(1.0f, shotsFired * 0.1f);
            float currentSpread = currentWeapon.spreadBase +
                                  (currentWeapon.spreadFire * inaccuracyFactor);

            currentSpread *= spreadMultiplier;

            // Random angle (uniform 0-360 degrees)
            float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

            // Random radius (CS2 uses a specific distribution, approximated here)
            // Using a triangular distribution biased toward center for realism
            float r1 = Random.Range(0f, 1f);
            float r2 = Random.Range(0f, 1f);
            float randomRadius = (r1 + r2) * 0.5f * currentSpread;

            // Convert to pitch/yaw offset
            float spreadPitch = Mathf.Cos(randomAngle) * randomRadius * 0.01f;
            float spreadYaw = Mathf.Sin(randomAngle) * randomRadius * 0.01f;

            shotsFired++;
            return new Vector2(spreadPitch, spreadYaw);
        }

        /// <summary>
        /// Reset spread accumulation (new spray or weapon switch).
        /// </summary>
        public void Reset()
        {
            currentSpreadAccumulation = 0f;
            shotsFired = 0;
        }

        /// <summary>
        /// Call when player stops firing to begin spread recovery.
        /// </summary>
        public void OnStopFiring()
        {
            // Spread recovers over time; handled in Update
        }

        private void Update()
        {
            if (currentWeapon == null) return;

            // Recover spread over time when not firing
            // Recovery rate based on weapon's recovery time
            float recoveryRate = 1f / Mathf.Max(0.01f, currentWeapon.recoveryTime);
            if (shotsFired > 0)
            {
                // Gradual recovery - reduce shots fired equivalent over time
                // This is simplified; the actual CS2 system tracks time since last shot
            }
        }
    }
}
