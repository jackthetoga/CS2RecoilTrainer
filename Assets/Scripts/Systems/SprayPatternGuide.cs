using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Visualizes the ideal spray pattern as ghost dots on the wall.
    /// Shows where bullets should land if recoil is perfectly compensated.
    /// Also computes accuracy score by comparing actual impacts to ideal positions.
    /// </summary>
    public class SprayPatternGuide : MonoBehaviour
    {
        [Header("Visualization")]
        [SerializeField] private bool showGuide = true;
        [SerializeField] private float dotSize = 0.03f;
        [SerializeField] private Color guideColor = new Color(0.5f, 0.8f, 1f, 0.6f);
        [SerializeField] private Color goodHitColor = new Color(0.2f, 1f, 0.2f, 0.8f);
        [SerializeField] private Color badHitColor = new Color(1f, 0.2f, 0.2f, 0.8f);

        [Header("Scoring")]
        [SerializeField] private float perfectDistance = 0.1f;  // Within this = perfect hit
        [SerializeField] private float acceptableDistance = 0.5f; // Within this = acceptable

        private List<GameObject> guideDots = new List<GameObject>();
        private Material guideMaterial;

        private Weapon.WeaponData currentWeapon;
        private AccuracyTracker accuracyTracker;

        public bool ShowGuide
        {
            get => showGuide;
            set
            {
                showGuide = value;
                SetGuideVisible(showGuide);
            }
        }

        private void Start()
        {
            accuracyTracker = FindFirstObjectByType<AccuracyTracker>();

            CreateMaterial();

            // Subscribe to weapon changes
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnWeaponChanged += OnWeaponChanged;
                weaponManager.OnBulletHit += OnBulletHit;

                if (weaponManager.CurrentWeapon != null)
                    OnWeaponChanged(weaponManager.CurrentWeapon);
            }
        }

        private void CreateMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null || shader.name == "Hidden/InternalErrorShader")
                shader = Shader.Find("Unlit/Color");

            guideMaterial = new Material(shader);
            guideMaterial.color = guideColor;
        }

        private void OnWeaponChanged(Weapon.WeaponData weapon)
        {
            currentWeapon = weapon;
            RegenerateGuideDots();
        }

        /// <summary>
        /// Regenerate the guide dots for the current weapon.
        /// </summary>
        private void RegenerateGuideDots()
        {
            ClearGuideDots();
            if (currentWeapon == null || currentWeapon.sprayTable == null) return;

            // Find the target wall
            GameObject wall = GameObject.FindWithTag("TargetWall");
            if (wall == null) return;

            Vector3 wallCenter = wall.transform.position;
            Vector3 wallNormal = -wall.transform.forward; // Wall faces back toward player

            // Find player position for calculating spray positions
            var mouseLook = FindFirstObjectByType<Player.MouseLook>();
            if (mouseLook == null) return;

            Vector3 playerPos = mouseLook.transform.position;
            float distToWall = Vector3.Distance(playerPos, wallCenter);

            // Generate a dot for each bullet in the spray table
            for (int i = 0; i < currentWeapon.sprayTable.Length; i++)
            {
                // Calculate where this bullet would hit if the player doesn't move the mouse
                // The spray table shows the cumulative recoil offset
                Vector2 recoil = currentWeapon.GetCumulativeRecoil(i);

                // Scale recoil by weapon_recoil_scale (default 2.0)
                recoil *= 2.0f;

                // Convert angle offset to position on wall
                // At the wall distance, 1 degree of angle = distance * tan(1 degree)
                float xOffset = Mathf.Tan(recoil.y * Mathf.Deg2Rad) * distToWall;
                float yOffset = Mathf.Tan(recoil.x * Mathf.Deg2Rad) * distToWall;

                Vector3 dotPosition = wallCenter + wallNormal * 0.01f; // Slightly in front of wall
                dotPosition += Vector3.right * xOffset;
                dotPosition += Vector3.up * yOffset;

                // Create dot
                GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Quad);
                dot.name = $"GuideDot_{i}";
                dot.transform.SetParent(transform);
                dot.transform.position = dotPosition;
                dot.transform.rotation = Quaternion.LookRotation(-wallNormal);
                dot.transform.localScale = Vector3.one * dotSize;

                // Remove collider
                var collider = dot.GetComponent<Collider>();
                if (collider != null) Object.Destroy(collider);

                // Set material with index-based color gradient
                Material dotMat = new Material(guideMaterial);
                float t = (float)i / currentWeapon.sprayTable.Length;
                dotMat.color = Color.Lerp(guideColor, new Color(1f, 0.6f, 0.2f, 0.6f), t);
                dot.GetComponent<Renderer>().material = dotMat;

                dot.SetActive(showGuide);
                guideDots.Add(dot);
            }
        }

        private void OnBulletHit(Vector3 hitPoint, bool hitTarget)
        {
            if (currentWeapon == null || !showGuide) return;

            // Find the closest guide dot to this impact
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager == null) return;

            int bulletIndex = weaponManager.TotalShotsFired - 1;
            if (bulletIndex < 0 || bulletIndex >= guideDots.Count) return;

            // Calculate distance from impact to ideal position
            Vector3 idealPos = guideDots[bulletIndex].transform.position;
            float distance = Vector3.Distance(hitPoint, idealPos);

            // Color the guide dot based on accuracy
            Color hitColor;
            if (distance <= perfectDistance)
                hitColor = goodHitColor;
            else if (distance <= acceptableDistance)
                hitColor = Color.Lerp(goodHitColor, badHitColor, (distance - perfectDistance) / (acceptableDistance - perfectDistance));
            else
                hitColor = badHitColor;

            Renderer dotRenderer = guideDots[bulletIndex].GetComponent<Renderer>();
            if (dotRenderer != null)
            {
                dotRenderer.material.color = hitColor;
                guideDots[bulletIndex].transform.localScale = Vector3.one * (dotSize * 1.5f);
            }

            // Feed to accuracy tracker
            if (accuracyTracker != null)
                accuracyTracker.RecordWallAccuracyDistance(distance);
        }

        /// <summary>
        /// Calculate the accuracy score for a completed spray.
        /// Returns a score from 0.0 (terrible) to 1.0 (perfect).
        /// </summary>
        public float CalculateSprayScore(Vector3[] actualImpacts)
        {
            if (currentWeapon == null || guideDots.Count == 0 || actualImpacts.Length == 0)
                return 0f;

            float totalScore = 0f;
            int count = Mathf.Min(actualImpacts.Length, guideDots.Count);

            for (int i = 0; i < count; i++)
            {
                Vector3 idealPos = guideDots[i].transform.position;
                float dist = Vector3.Distance(actualImpacts[i], idealPos);

                if (dist <= perfectDistance)
                    totalScore += 1f;
                else if (dist <= acceptableDistance)
                    totalScore += 1f - (dist - perfectDistance) / (acceptableDistance - perfectDistance);
            }

            return totalScore / count;
        }

        /// <summary>
        /// Get letter grade from score.
        /// </summary>
        public static string GetLetterGrade(float score)
        {
            if (score >= 0.95f) return "S";
            if (score >= 0.85f) return "A";
            if (score >= 0.70f) return "B";
            if (score >= 0.50f) return "C";
            return "D";
        }

        private void SetGuideVisible(bool visible)
        {
            foreach (var dot in guideDots)
            {
                if (dot != null)
                    dot.SetActive(visible);
            }
        }

        private void ClearGuideDots()
        {
            foreach (var dot in guideDots)
            {
                if (dot != null)
                    Destroy(dot);
            }
            guideDots.Clear();
        }
    }
}
