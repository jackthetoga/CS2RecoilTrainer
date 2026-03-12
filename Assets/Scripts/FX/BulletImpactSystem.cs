using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.FX
{
    /// <summary>
    /// Manages bullet impact decals on walls and surfaces.
    /// Uses object pooling for performance.
    /// </summary>
    public class BulletImpactSystem : MonoBehaviour
    {
        [Header("Impact Settings")]
        [SerializeField] private float decalSize = 0.04f;
        [SerializeField] private float decalOffset = 0.001f; // Offset from surface to prevent z-fighting
        [SerializeField] private Color impactColor = new Color(0.15f, 0.15f, 0.15f);
        [SerializeField] private Color targetHitColor = new Color(1f, 0.3f, 0.1f);

        [Header("Pool Settings")]
        [SerializeField] private int poolSize = 200;

        private List<GameObject> decalPool = new List<GameObject>();
        private List<GameObject> activeDecals = new List<GameObject>();
        private int poolIndex;

        private Material decalMaterial;
        private Material targetHitMaterial;

        // Track impacts for scoring
        private List<Vector3> impactPositions = new List<Vector3>();

        public List<Vector3> ImpactPositions => impactPositions;
        public int ActiveDecalCount => activeDecals.Count;

        private void Awake()
        {
            CreateMaterials();
            InitializePool();
        }

        private void CreateMaterials()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null || shader.name == "Hidden/InternalErrorShader")
                shader = Shader.Find("Unlit/Color");

            decalMaterial = new Material(shader);
            decalMaterial.color = impactColor;

            targetHitMaterial = new Material(shader);
            targetHitMaterial.color = targetHitColor;
        }

        private void InitializePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject decal = CreateDecalObject();
                decal.SetActive(false);
                decalPool.Add(decal);
            }
        }

        private GameObject CreateDecalObject()
        {
            GameObject decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
            decal.name = "BulletDecal";
            decal.transform.SetParent(transform);
            decal.transform.localScale = new Vector3(decalSize, decalSize, 1f);

            // Remove collider to prevent interference with raycasts
            var collider = decal.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);

            decal.GetComponent<Renderer>().material = decalMaterial;

            return decal;
        }

        /// <summary>
        /// Spawn a bullet impact decal at the hit point.
        /// </summary>
        public void SpawnImpact(Vector3 position, Vector3 normal, GameObject hitObject)
        {
            GameObject decal = GetPooledDecal();
            if (decal == null) return;

            // Position decal slightly in front of the surface
            decal.transform.position = position + normal * decalOffset;
            decal.transform.rotation = Quaternion.LookRotation(-normal);

            // Color based on what was hit
            bool isTarget = hitObject.GetComponent<Targets.SphereTarget>() != null;
            decal.GetComponent<Renderer>().material = isTarget ? targetHitMaterial : decalMaterial;

            decal.SetActive(true);
            activeDecals.Add(decal);
            impactPositions.Add(position);
        }

        private GameObject GetPooledDecal()
        {
            // Try to find an inactive decal
            for (int i = 0; i < poolSize; i++)
            {
                int idx = (poolIndex + i) % poolSize;
                if (!decalPool[idx].activeSelf)
                {
                    poolIndex = (idx + 1) % poolSize;
                    return decalPool[idx];
                }
            }

            // All in use - recycle the oldest
            if (activeDecals.Count > 0)
            {
                GameObject oldest = activeDecals[0];
                activeDecals.RemoveAt(0);
                oldest.SetActive(false);
                return oldest;
            }

            // Expand pool if somehow everything is used
            GameObject newDecal = CreateDecalObject();
            decalPool.Add(newDecal);
            poolSize++;
            return newDecal;
        }

        /// <summary>
        /// Clear all active bullet impact decals.
        /// </summary>
        public void ClearAllImpacts()
        {
            foreach (var decal in activeDecals)
            {
                if (decal != null)
                    decal.SetActive(false);
            }
            activeDecals.Clear();
            impactPositions.Clear();
            poolIndex = 0;
        }

        /// <summary>
        /// Get the positions of all active impacts (for scoring).
        /// </summary>
        public Vector3[] GetImpactPositions()
        {
            return impactPositions.ToArray();
        }
    }
}
