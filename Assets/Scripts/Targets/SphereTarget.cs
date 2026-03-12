using UnityEngine;
using System;

namespace RecoilTrainer.Targets
{
    /// <summary>
    /// Movement pattern types for sphere targets.
    /// </summary>
    public enum TargetMovementType
    {
        Static,     // No movement
        Strafing,   // Left-right horizontal movement
        Erratic,    // Random direction changes at intervals
        Vertical,   // Up-down movement
        Circular    // Circular orbit pattern
    }

    /// <summary>
    /// Individual sphere target with configurable movement patterns.
    /// Kovaak's-style target behavior with hit detection.
    /// </summary>
    public class SphereTarget : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private TargetMovementType movementType = TargetMovementType.Static;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float moveRange = 3f;
        [SerializeField] private float directionChangeInterval = 0.8f; // For erratic mode

        [Header("Appearance")]
        [SerializeField] private float radius = 0.3f;
        [SerializeField] private Color normalColor = new Color(1f, 0.2f, 0.1f);
        [SerializeField] private Color hitFlashColor = Color.white;

        [Header("Health")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private bool destroyOnKill = false;

        // State
        private Vector3 originPosition;
        private Vector3 moveDirection;
        private float directionTimer;
        private int currentHealth;
        private bool isAlive = true;
        private float hitFlashTimer;

        private Renderer meshRenderer;
        private Material normalMaterial;
        private Material hitMaterial;

        // Events
        public event Action<SphereTarget> OnDestroyed;
        public event Action<SphereTarget, Vector3> OnTargetHit;

        public bool IsAlive => isAlive;
        public int CurrentHealth => currentHealth;
        public float Radius => radius;
        public TargetMovementType MovementType => movementType;

        private void Awake()
        {
            meshRenderer = GetComponent<Renderer>();
            if (meshRenderer == null)
                meshRenderer = GetComponentInChildren<Renderer>();

            CreateMaterials();
            currentHealth = maxHealth;
            originPosition = transform.position;

            // Initial random direction for movement
            PickRandomDirection();
        }

        private void CreateMaterials()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null || shader.name == "Hidden/InternalErrorShader")
                shader = Shader.Find("Standard");

            normalMaterial = new Material(shader);
            normalMaterial.color = normalColor;
            normalMaterial.SetFloat("_Smoothness", 0.7f);

            hitMaterial = new Material(shader);
            hitMaterial.color = hitFlashColor;
            hitMaterial.EnableKeyword("_EMISSION");
            hitMaterial.SetColor("_EmissionColor", hitFlashColor * 2f);

            if (meshRenderer != null)
                meshRenderer.material = normalMaterial;
        }

        private void Update()
        {
            if (!isAlive) return;

            // Handle movement
            switch (movementType)
            {
                case TargetMovementType.Strafing:
                    UpdateStrafing();
                    break;
                case TargetMovementType.Erratic:
                    UpdateErratic();
                    break;
                case TargetMovementType.Vertical:
                    UpdateVertical();
                    break;
                case TargetMovementType.Circular:
                    UpdateCircular();
                    break;
            }

            // Handle hit flash
            if (hitFlashTimer > 0)
            {
                hitFlashTimer -= Time.deltaTime;
                if (hitFlashTimer <= 0 && meshRenderer != null)
                {
                    meshRenderer.material = normalMaterial;
                }
            }
        }

        private void UpdateStrafing()
        {
            // Ping-pong left/right
            float offset = Mathf.PingPong(Time.time * moveSpeed, moveRange * 2f) - moveRange;
            Vector3 newPos = originPosition;
            newPos.x += offset;
            transform.position = newPos;
        }

        private void UpdateErratic()
        {
            directionTimer -= Time.deltaTime;
            if (directionTimer <= 0f)
            {
                PickRandomDirection();
                directionTimer = directionChangeInterval + UnityEngine.Random.Range(-0.3f, 0.3f);
            }

            // Move in current direction
            Vector3 newPos = transform.position + moveDirection * moveSpeed * Time.deltaTime;

            // Clamp to movement range
            Vector3 offset = newPos - originPosition;
            if (offset.magnitude > moveRange)
            {
                offset = offset.normalized * moveRange;
                newPos = originPosition + offset;
                PickRandomDirection();
            }

            transform.position = newPos;
        }

        private void UpdateVertical()
        {
            float offset = Mathf.PingPong(Time.time * moveSpeed, moveRange * 2f) - moveRange;
            Vector3 newPos = originPosition;
            newPos.y += offset;
            transform.position = newPos;
        }

        private void UpdateCircular()
        {
            float angle = Time.time * moveSpeed;
            float x = Mathf.Cos(angle) * moveRange;
            float y = Mathf.Sin(angle) * moveRange * 0.5f;
            transform.position = originPosition + new Vector3(x, y, 0f);
        }

        private void PickRandomDirection()
        {
            float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
            moveDirection = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle) * 0.5f, 0f).normalized;
        }

        /// <summary>
        /// Called when this target is hit by a bullet.
        /// </summary>
        public void OnHit(Vector3 hitPoint)
        {
            if (!isAlive) return;

            currentHealth -= 34; // ~3 hits to kill

            // Flash white
            if (meshRenderer != null)
                meshRenderer.material = hitMaterial;
            hitFlashTimer = 0.08f;

            OnTargetHit?.Invoke(this, hitPoint);

            if (currentHealth <= 0)
            {
                Kill();
            }
        }

        /// <summary>
        /// Kill the target.
        /// </summary>
        public void Kill()
        {
            isAlive = false;
            OnDestroyed?.Invoke(this);

            if (destroyOnKill)
            {
                Destroy(gameObject, 0.1f);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Respawn the target at a new position.
        /// </summary>
        public void Respawn(Vector3 newPosition)
        {
            originPosition = newPosition;
            transform.position = newPosition;
            currentHealth = maxHealth;
            isAlive = true;
            hitFlashTimer = 0f;

            if (meshRenderer != null)
                meshRenderer.material = normalMaterial;

            gameObject.SetActive(true);
        }

        /// <summary>
        /// Configure the target's properties.
        /// </summary>
        public void Configure(TargetMovementType movement, float speed, float range, float size)
        {
            movementType = movement;
            moveSpeed = speed;
            moveRange = range;
            radius = size;
            transform.localScale = Vector3.one * (radius * 2f);
        }
    }
}
