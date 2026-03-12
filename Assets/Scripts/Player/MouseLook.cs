using UnityEngine;

namespace RecoilTrainer.Player
{
    /// <summary>
    /// Handles first-person mouse look with CS2-matching sensitivity.
    /// Applies raw mouse input to camera rotation.
    /// ViewPunch and AimPunch are applied externally via public methods.
    /// </summary>
    public class MouseLook : MonoBehaviour
    {
        [Header("Sensitivity")]
        [SerializeField] private float sensitivity = 2.0f;
        [SerializeField] private bool rawInput = true;

        [Header("FOV")]
        [SerializeField] private float fieldOfView = 90f;
        private float defaultFOV = 90f;

        [Header("Clamp")]
        [SerializeField] private float minPitch = -89f;
        [SerializeField] private float maxPitch = 89f;

        private float yaw;
        private float pitch;

        // External punch offsets (set by ViewPunchController)
        private Vector2 viewPunchOffset;

        private Camera playerCamera;

        public float Sensitivity
        {
            get => sensitivity;
            set => sensitivity = value;
        }

        public bool RawInput
        {
            get => rawInput;
            set => rawInput = value;
        }

        public float FieldOfView
        {
            get => fieldOfView;
            set
            {
                fieldOfView = value;
                if (playerCamera != null)
                    playerCamera.fieldOfView = fieldOfView;
            }
        }

        /// <summary>
        /// Current aim rotation without any punch applied (pure player aim).
        /// </summary>
        public Quaternion AimRotation => Quaternion.Euler(pitch, yaw, 0f);

        /// <summary>
        /// Current pitch in degrees.
        /// </summary>
        public float Pitch => pitch;

        /// <summary>
        /// Current yaw in degrees.
        /// </summary>
        public float Yaw => yaw;

        private void Awake()
        {
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera == null)
                playerCamera = Camera.main;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector3 euler = transform.eulerAngles;
            yaw = euler.y;
            pitch = euler.x;
            if (pitch > 180f) pitch -= 360f;
        }

        private void Update()
        {
            // Read mouse input
            float mouseX, mouseY;
            if (rawInput)
            {
                mouseX = Input.GetAxisRaw("Mouse X");
                mouseY = Input.GetAxisRaw("Mouse Y");
            }
            else
            {
                mouseX = Input.GetAxis("Mouse X");
                mouseY = Input.GetAxis("Mouse Y");
            }

            // CS2 sensitivity formula: sens * (FOV / defaultFOV)
            // In CS2, sensitivity scales with FOV
            float fovScale = fieldOfView / defaultFOV;
            float effectiveSens = sensitivity * fovScale;

            yaw += mouseX * effectiveSens;
            pitch -= mouseY * effectiveSens;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            // Apply base rotation + view punch offset (visual only)
            Quaternion baseRotation = Quaternion.Euler(pitch, yaw, 0f);
            Quaternion punchRotation = Quaternion.Euler(viewPunchOffset.x, viewPunchOffset.y, 0f);
            transform.rotation = baseRotation * punchRotation;

            // Update camera FOV
            if (playerCamera != null && Mathf.Abs(playerCamera.fieldOfView - fieldOfView) > 0.01f)
                playerCamera.fieldOfView = fieldOfView;
        }

        /// <summary>
        /// Set view punch offset (visual camera shake, does not affect aim).
        /// Called by ViewPunchController each frame.
        /// </summary>
        public void SetViewPunchOffset(Vector2 punchPitchYaw)
        {
            viewPunchOffset = punchPitchYaw;
        }

        /// <summary>
        /// Get the pure aim direction (without view punch) for bullet trajectory.
        /// </summary>
        public Vector3 GetAimForward()
        {
            return Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        }

        public void SetCursorLock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
