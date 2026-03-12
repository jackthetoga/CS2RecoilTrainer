using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// Creates and animates a simple weapon viewmodel.
    /// Shows a procedural weapon shape that kicks back on fire.
    /// Attach to the camera or Player object.
    /// </summary>
    public class WeaponViewModel : MonoBehaviour
    {
        [Header("Position")]
        [SerializeField] private Vector3 restPosition = new Vector3(0.25f, -0.2f, 0.5f);
        [SerializeField] private Vector3 fireKickback = new Vector3(0f, 0.02f, -0.06f);
        [SerializeField] private float kickSpeed = 15f;
        [SerializeField] private float returnSpeed = 10f;

        private Transform viewmodelRoot;
        private Transform barrelEnd; // For muzzle flash positioning
        private FX.MuzzleFlash muzzleFlash;

        private Vector3 currentOffset;
        private bool isKicking;

        public Transform BarrelEnd => barrelEnd;

        private void Start()
        {
            CreateViewmodel();
            SubscribeToEvents();
        }

        private void CreateViewmodel()
        {
            // Find camera
            Camera cam = Camera.main;
            if (cam == null) return;

            // Root object parented to camera
            GameObject root = new GameObject("WeaponViewmodel");
            root.transform.SetParent(cam.transform);
            root.transform.localPosition = restPosition;
            root.transform.localRotation = Quaternion.identity;
            viewmodelRoot = root.transform;

            // Create a simple weapon shape using primitives
            // Body (long cylinder)
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "WeaponBody";
            body.transform.SetParent(viewmodelRoot);
            body.transform.localPosition = new Vector3(0, 0, 0.15f);
            body.transform.localScale = new Vector3(0.04f, 0.04f, 0.35f);
            body.transform.localRotation = Quaternion.identity;
            SetupViewmodelPart(body, new Color(0.2f, 0.2f, 0.22f));

            // Grip
            GameObject grip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            grip.name = "WeaponGrip";
            grip.transform.SetParent(viewmodelRoot);
            grip.transform.localPosition = new Vector3(0, -0.06f, 0.02f);
            grip.transform.localScale = new Vector3(0.035f, 0.08f, 0.04f);
            grip.transform.localRotation = Quaternion.Euler(15, 0, 0);
            SetupViewmodelPart(grip, new Color(0.15f, 0.12f, 0.08f));

            // Magazine
            GameObject mag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mag.name = "Magazine";
            mag.transform.SetParent(viewmodelRoot);
            mag.transform.localPosition = new Vector3(0, -0.06f, 0.1f);
            mag.transform.localScale = new Vector3(0.025f, 0.09f, 0.03f);
            mag.transform.localRotation = Quaternion.Euler(5, 0, 0);
            SetupViewmodelPart(mag, new Color(0.18f, 0.18f, 0.2f));

            // Barrel end point (for muzzle flash)
            GameObject barrelObj = new GameObject("BarrelEnd");
            barrelObj.transform.SetParent(viewmodelRoot);
            barrelObj.transform.localPosition = new Vector3(0, 0.01f, 0.33f);
            barrelEnd = barrelObj.transform;

            // Add muzzle flash
            muzzleFlash = barrelObj.AddComponent<FX.MuzzleFlash>();

            currentOffset = Vector3.zero;
        }

        private void SetupViewmodelPart(GameObject part, Color color)
        {
            // Remove collider
            var collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);

            // Set material
            Renderer renderer = part.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null || shader.name == "Hidden/InternalErrorShader")
                shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = color;
            mat.SetFloat("_Smoothness", 0.6f);
            mat.SetFloat("_Metallic", 0.8f);
            renderer.material = mat;

            // Set layer to make it render on top (optional, requires camera setup)
            // part.layer = LayerMask.NameToLayer("Viewmodel");
        }

        private void SubscribeToEvents()
        {
            var weaponManager = FindFirstObjectByType<WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnBulletHit += OnFired;
            }
        }

        private void OnFired(Vector3 hitPoint, bool hitTarget)
        {
            isKicking = true;

            // Trigger muzzle flash
            if (muzzleFlash != null)
                muzzleFlash.Flash();
        }

        private void LateUpdate()
        {
            if (viewmodelRoot == null) return;

            // Animate kickback
            if (isKicking)
            {
                currentOffset = Vector3.Lerp(currentOffset, fireKickback, Time.deltaTime * kickSpeed);
                if (Vector3.Distance(currentOffset, fireKickback) < 0.001f)
                    isKicking = false;
            }
            else
            {
                currentOffset = Vector3.Lerp(currentOffset, Vector3.zero, Time.deltaTime * returnSpeed);
            }

            viewmodelRoot.localPosition = restPosition + currentOffset;
        }
    }
}
