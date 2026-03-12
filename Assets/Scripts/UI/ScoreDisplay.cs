using UnityEngine;
using UnityEngine.UI;

namespace RecoilTrainer.UI
{
    /// <summary>
    /// Displays spray accuracy score after each spray.
    /// Shows letter grade, percentage, and fades out after a duration.
    /// </summary>
    public class ScoreDisplay : MonoBehaviour
    {
        [Header("Display Settings")]
        [SerializeField] private float displayDuration = 3f;
        [SerializeField] private float fadeSpeed = 2f;
        [SerializeField] private float scalePunchAmount = 1.3f;

        private Text gradeText;
        private Text percentText;
        private Text hitCountText;
        private CanvasGroup canvasGroup;

        private float displayTimer;
        private bool isShowing;

        private void Awake()
        {
            CreateScoreUI();
        }

        private void Start()
        {
            // Subscribe to events
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnSprayComplete += OnSprayComplete;
            }

            // Also subscribe to target stats
            var targetManager = FindFirstObjectByType<Targets.TargetManager>();
            if (targetManager != null)
            {
                targetManager.OnHitStatsChanged += OnHitStatsChanged;
            }

            // Hide initially
            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
        }

        private void CreateScoreUI()
        {
            // Create canvas
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 90;
            }

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            // Grade text (large, center-right)
            GameObject gradeObj = new GameObject("GradeText");
            gradeObj.transform.SetParent(transform);
            gradeText = gradeObj.AddComponent<Text>();
            gradeText.font = UIManager.DefaultFont;
            gradeText.fontSize = 72;
            gradeText.alignment = TextAnchor.MiddleCenter;
            gradeText.color = Color.white;

            RectTransform gradeRect = gradeText.rectTransform;
            gradeRect.anchorMin = new Vector2(0.5f, 0.6f);
            gradeRect.anchorMax = new Vector2(0.5f, 0.6f);
            gradeRect.anchoredPosition = new Vector2(200, 0);
            gradeRect.sizeDelta = new Vector2(200, 100);

            // Percentage text
            GameObject pctObj = new GameObject("PercentText");
            pctObj.transform.SetParent(transform);
            percentText = pctObj.AddComponent<Text>();
            percentText.font = UIManager.DefaultFont;
            percentText.fontSize = 32;
            percentText.alignment = TextAnchor.MiddleCenter;
            percentText.color = new Color(0.9f, 0.9f, 0.9f);

            RectTransform pctRect = percentText.rectTransform;
            pctRect.anchorMin = new Vector2(0.5f, 0.6f);
            pctRect.anchorMax = new Vector2(0.5f, 0.6f);
            pctRect.anchoredPosition = new Vector2(200, -60);
            pctRect.sizeDelta = new Vector2(200, 50);

            // Hit count text
            GameObject hitObj = new GameObject("HitCountText");
            hitObj.transform.SetParent(transform);
            hitCountText = hitObj.AddComponent<Text>();
            hitCountText.font = UIManager.DefaultFont;
            hitCountText.fontSize = 24;
            hitCountText.alignment = TextAnchor.MiddleCenter;
            hitCountText.color = new Color(0.7f, 0.7f, 0.7f);

            RectTransform hitRect = hitCountText.rectTransform;
            hitRect.anchorMin = new Vector2(0.5f, 0.6f);
            hitRect.anchorMax = new Vector2(0.5f, 0.6f);
            hitRect.anchoredPosition = new Vector2(200, -95);
            hitRect.sizeDelta = new Vector2(200, 40);
        }

        private void Update()
        {
            if (isShowing)
            {
                displayTimer -= Time.unscaledDeltaTime;
                if (displayTimer <= 0f)
                {
                    isShowing = false;
                }
            }

            // Fade
            float targetAlpha = isShowing ? 1f : 0f;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha,
                    Time.unscaledDeltaTime * fadeSpeed);
            }
        }

        private void OnSprayComplete()
        {
            // Calculate score
            var impactSystem = FindFirstObjectByType<FX.BulletImpactSystem>();
            var sprayGuide = FindFirstObjectByType<Systems.SprayPatternGuide>();

            if (impactSystem != null && sprayGuide != null)
            {
                Vector3[] impacts = impactSystem.GetImpactPositions();
                float score = sprayGuide.CalculateSprayScore(impacts);
                string grade = Systems.SprayPatternGuide.GetLetterGrade(score);

                ShowScore(grade, score * 100f, impacts.Length);
            }
        }

        private void OnHitStatsChanged(int hits, int total)
        {
            // Update live hit counter during target modes
            if (hitCountText != null && total > 0)
            {
                float pct = (float)hits / total * 100f;
                hitCountText.text = $"{hits}/{total} ({pct:F0}%)";
            }
        }

        /// <summary>
        /// Show the score overlay.
        /// </summary>
        public void ShowScore(string grade, float percentage, int bulletCount)
        {
            if (gradeText != null)
            {
                gradeText.text = grade;
                gradeText.color = GetGradeColor(grade);
            }

            if (percentText != null)
                percentText.text = $"{percentage:F1}%";

            if (hitCountText != null)
                hitCountText.text = $"{bulletCount} bullets";

            isShowing = true;
            displayTimer = displayDuration;
        }

        private Color GetGradeColor(string grade)
        {
            switch (grade)
            {
                case "S": return new Color(1f, 0.85f, 0.1f); // Gold
                case "A": return new Color(0.2f, 1f, 0.2f);  // Green
                case "B": return new Color(0.2f, 0.7f, 1f);  // Blue
                case "C": return new Color(1f, 0.6f, 0.1f);  // Orange
                default: return new Color(1f, 0.2f, 0.2f);   // Red
            }
        }
    }
}
