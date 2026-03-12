using UnityEngine;

namespace RecoilTrainer.FX
{
    /// <summary>
    /// Simple muzzle flash effect using a point light flash and optional particle.
    /// Attach to the weapon viewmodel's muzzle point.
    /// </summary>
    public class MuzzleFlash : MonoBehaviour
    {
        [Header("Flash Settings")]
        [SerializeField] private float flashDuration = 0.04f;
        [SerializeField] private float flashIntensity = 3.0f;
        [SerializeField] private Color flashColor = new Color(1f, 0.85f, 0.4f);
        [SerializeField] private float flashRange = 5f;

        private Light flashLight;
        private float flashTimer;
        private bool isFlashing;

        // Simple quad-based flash sprite
        private GameObject flashSprite;

        private void Awake()
        {
            // Create flash light
            flashLight = gameObject.AddComponent<Light>();
            flashLight.type = LightType.Point;
            flashLight.color = flashColor;
            flashLight.intensity = 0f;
            flashLight.range = flashRange;

            // Create a simple flash sprite
            flashSprite = GameObject.CreatePrimitive(PrimitiveType.Quad);
            flashSprite.name = "FlashSprite";
            flashSprite.transform.SetParent(transform);
            flashSprite.transform.localPosition = Vector3.zero;
            flashSprite.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);

            var collider = flashSprite.GetComponent<Collider>();
            if (collider != null) Destroy(collider);

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null || shader.name == "Hidden/InternalErrorShader")
                shader = Shader.Find("Unlit/Color");
            Material mat = new Material(shader);
            mat.color = flashColor;
            flashSprite.GetComponent<Renderer>().material = mat;
            flashSprite.SetActive(false);
        }

        private void Update()
        {
            if (isFlashing)
            {
                flashTimer -= Time.deltaTime;
                float t = flashTimer / flashDuration;
                flashLight.intensity = flashIntensity * t;

                if (flashTimer <= 0f)
                {
                    isFlashing = false;
                    flashLight.intensity = 0f;
                    flashSprite.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Trigger the muzzle flash effect.
        /// </summary>
        public void Flash()
        {
            isFlashing = true;
            flashTimer = flashDuration;
            flashLight.intensity = flashIntensity;
            flashSprite.SetActive(true);

            // Random rotation for variety
            flashSprite.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
        }
    }
}
