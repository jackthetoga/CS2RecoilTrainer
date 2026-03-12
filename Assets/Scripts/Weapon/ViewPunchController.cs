using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// CS2-accurate recoil system: Layer 2 - View Punch.
    /// Visual-only camera shake that does NOT affect bullet trajectory.
    /// Decays quickly using exponential + linear decay.
    /// </summary>
    public class ViewPunchController : MonoBehaviour
    {
        [Header("CS2 ConVars")]
        [Tooltip("weapon_recoil_view_punch_extra: visual punch multiplier")]
        [SerializeField] private float viewPunchExtra = 0.055f;

        [Header("Decay Settings")]
        [SerializeField] private float decaySpeed = 18.0f;
        [SerializeField] private float decayExponent = 6.0f;
        [SerializeField] private float springStrength = 65.0f;
        [SerializeField] private float springDamping = 8.0f;

        // Current state
        private Vector2 viewPunchAngle;
        private Vector2 viewPunchVelocity;

        private Player.MouseLook mouseLook;

        /// <summary>
        /// Current view punch angle (pitch, yaw) in degrees.
        /// </summary>
        public Vector2 ViewPunchAngle => viewPunchAngle;

        private void Awake()
        {
            mouseLook = FindFirstObjectByType<Player.MouseLook>();
        }

        private void LateUpdate()
        {
            // Apply spring-based decay
            DecayViewPunch();

            // Send the view punch offset to the mouse look controller
            if (mouseLook != null)
            {
                mouseLook.SetViewPunchOffset(viewPunchAngle);
            }
        }

        /// <summary>
        /// Add a view punch kick when a shot is fired.
        /// Called by WeaponManager on each shot.
        /// </summary>
        public void AddPunch(Vector2 recoilDelta)
        {
            // View punch is a fraction of the aim punch, for visual effect only
            Vector2 punchToAdd = recoilDelta * viewPunchExtra;

            // Add some random variance for visual feel
            punchToAdd.x += Random.Range(-0.3f, 0.1f);
            punchToAdd.y += Random.Range(-0.15f, 0.15f);

            viewPunchVelocity += punchToAdd * springStrength;
        }

        /// <summary>
        /// Decay view punch using spring physics.
        /// This creates the snappy camera shake feel of CS2.
        /// </summary>
        private void DecayViewPunch()
        {
            float dt = Time.deltaTime;

            if (viewPunchAngle.sqrMagnitude < 0.0001f && viewPunchVelocity.sqrMagnitude < 0.0001f)
            {
                viewPunchAngle = Vector2.zero;
                viewPunchVelocity = Vector2.zero;
                return;
            }

            // Spring force pulls punch back to zero
            Vector2 springForce = -viewPunchAngle * springStrength;

            // Damping force slows the velocity
            Vector2 dampingForce = -viewPunchVelocity * springDamping;

            // Update velocity and position
            viewPunchVelocity += (springForce + dampingForce) * dt;
            viewPunchAngle += viewPunchVelocity * dt;

            // Additional exponential decay for fast settling
            float expDecay = Mathf.Pow(1f / decayExponent, dt * decaySpeed * 0.1f);
            viewPunchAngle *= expDecay;
            viewPunchVelocity *= expDecay;
        }

        /// <summary>
        /// Reset view punch state.
        /// </summary>
        public void Reset()
        {
            viewPunchAngle = Vector2.zero;
            viewPunchVelocity = Vector2.zero;
        }
    }
}
