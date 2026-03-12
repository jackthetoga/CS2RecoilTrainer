using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// CS2-accurate recoil system: Layer 1 - Aim Punch.
    /// Manages spray table progression, aim punch accumulation, and decay.
    /// The aim punch determines where bullets actually go.
    /// </summary>
    public class RecoilSystem : MonoBehaviour
    {
        [Header("CS2 ConVars")]
        [Tooltip("weapon_recoil_scale: multiplier on aim punch (CS2 default = 2.0)")]
        [SerializeField] private float recoilScale = 2.0f;

        [Header("Decay")]
        [SerializeField] private float decayLinear = 18.0f;
        [SerializeField] private float decayExponent = 3.5f;

        // Current state
        private Vector2 aimPunchAngle;    // Accumulated aim punch (pitch, yaw) in degrees
        private Vector2 aimPunchVelocity; // Velocity for smooth punch application
        private int currentBulletIndex;
        private WeaponData currentWeapon;
        private bool isFiring;
        private float timeSinceLastShot;

        /// <summary>
        /// Current aim punch offset in degrees (pitch, yaw).
        /// This affects where bullets land.
        /// </summary>
        public Vector2 AimPunchAngle => aimPunchAngle;

        /// <summary>
        /// Current bullet index in the spray table.
        /// </summary>
        public int CurrentBulletIndex => currentBulletIndex;

        public bool IsFiring => isFiring;

        public float RecoilScale
        {
            get => recoilScale;
            set => recoilScale = value;
        }

        /// <summary>
        /// Set the active weapon for recoil calculations.
        /// </summary>
        public void SetWeapon(WeaponData weapon)
        {
            currentWeapon = weapon;
            if (weapon != null)
            {
                decayLinear = weapon.punchAngleDecayRate;
                decayExponent = weapon.punchAngleDecayExponent;
            }
            Reset();
        }

        /// <summary>
        /// Called when a shot is fired. Advances the spray table and adds recoil.
        /// </summary>
        public void OnShot()
        {
            if (currentWeapon == null) return;

            isFiring = true;
            timeSinceLastShot = 0f;

            // Get the recoil delta for this bullet from the spray table
            Vector2 recoilDelta = currentWeapon.GetRecoilDelta(currentBulletIndex);

            // Apply recoil scale (CS2: weapon_recoil_scale = 2.0)
            recoilDelta *= recoilScale;

            // Add variance based on weapon properties
            float angleVariance = Random.Range(-currentWeapon.recoilAngleVariance, currentWeapon.recoilAngleVariance) * 0.01f;
            float magVariance = Random.Range(-currentWeapon.recoilMagnitudeVariance, currentWeapon.recoilMagnitudeVariance) * 0.01f;

            recoilDelta.x *= (1f + magVariance);
            recoilDelta.y += angleVariance;

            // Accumulate aim punch
            aimPunchAngle += recoilDelta;

            // Advance bullet index
            currentBulletIndex++;
            if (currentBulletIndex >= currentWeapon.magazineSize)
                currentBulletIndex = currentWeapon.magazineSize - 1;
        }

        /// <summary>
        /// Called when the player stops firing (mouse up).
        /// </summary>
        public void OnStopFiring()
        {
            isFiring = false;
        }

        private void Update()
        {
            timeSinceLastShot += Time.deltaTime;

            // Apply decay when not firing (or after a brief delay matching cycleTime)
            if (!isFiring || (currentWeapon != null && timeSinceLastShot > currentWeapon.cycleTime * 1.5f))
            {
                DecayPunchAngle();
            }

            // If punch is nearly zero and not firing, reset bullet index
            if (!isFiring && aimPunchAngle.sqrMagnitude < 0.01f)
            {
                aimPunchAngle = Vector2.zero;
                if (timeSinceLastShot > (currentWeapon != null ? currentWeapon.recoveryTime : 0.5f))
                {
                    currentBulletIndex = 0;
                }
            }
        }

        /// <summary>
        /// Decay the aim punch angle toward zero.
        /// Uses CS2-style exponential + linear decay.
        /// </summary>
        private void DecayPunchAngle()
        {
            float dt = Time.deltaTime;

            if (aimPunchAngle.sqrMagnitude < 0.001f)
            {
                aimPunchAngle = Vector2.zero;
                return;
            }

            // Exponential decay component
            float expDecay = Mathf.Pow(1f / decayExponent, dt * decayLinear * 0.5f);
            aimPunchAngle *= expDecay;

            // Linear decay component
            float linearDecayAmount = decayLinear * dt;
            float currentMag = aimPunchAngle.magnitude;
            if (currentMag > 0.001f)
            {
                float newMag = Mathf.Max(0f, currentMag - linearDecayAmount);
                aimPunchAngle = aimPunchAngle.normalized * newMag;
            }
        }

        /// <summary>
        /// Reset the recoil system (new spray).
        /// </summary>
        public void Reset()
        {
            aimPunchAngle = Vector2.zero;
            aimPunchVelocity = Vector2.zero;
            currentBulletIndex = 0;
            isFiring = false;
            timeSinceLastShot = 0f;
        }
    }
}
