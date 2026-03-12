using UnityEngine;
using UnityEngine.UI;

namespace RecoilTrainer.UI
{
    /// <summary>
    /// Renders a CS2-style dynamic crosshair using UI elements.
    /// Supports customization of size, color, gap, thickness, and dot.
    /// </summary>
    public class CrosshairRenderer : MonoBehaviour
    {
        [Header("Crosshair Settings")]
        [SerializeField] private float size = 5f;
        [SerializeField] private float gap = 3f;
        [SerializeField] private float thickness = 1f;
        [SerializeField] private Color crosshairColor = Color.green;
        [SerializeField] private bool showDot = true;
        [SerializeField] private bool showOutline = true;
        [SerializeField] private Color outlineColor = Color.black;

        [Header("Dynamic")]
        [SerializeField] private bool dynamicCrosshair = true;
        [SerializeField] private float dynamicMaxGap = 20f;
        [SerializeField] private float dynamicSpeed = 15f;

        private RectTransform[] crosshairLines = new RectTransform[4]; // top, bottom, left, right
        private RectTransform dotRect;
        private RectTransform[] outlineLines;
        private Image[] lineImages = new Image[4];
        private Image dotImage;

        private Canvas canvas;
        private float currentDynamicGap;

        public float Size { get => size; set { size = value; UpdateCrosshair(); } }
        public float Gap { get => gap; set { gap = value; UpdateCrosshair(); } }
        public float Thickness { get => thickness; set { thickness = value; UpdateCrosshair(); } }
        public Color CrosshairColor { get => crosshairColor; set { crosshairColor = value; UpdateColors(); } }
        public bool ShowDot { get => showDot; set { showDot = value; if (dotRect != null) dotRect.gameObject.SetActive(showDot); } }

        private void Awake()
        {
            // Create canvas if needed
            canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;
                gameObject.AddComponent<CanvasScaler>();
                gameObject.AddComponent<GraphicRaycaster>();
            }

            CreateCrosshairElements();
            currentDynamicGap = gap;
        }

        private void CreateCrosshairElements()
        {
            // Create container at screen center
            GameObject container = new GameObject("CrosshairContainer");
            RectTransform containerRect = container.AddComponent<RectTransform>();
            containerRect.SetParent(transform);
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.anchoredPosition = Vector2.zero;
            containerRect.sizeDelta = Vector2.zero;

            // Create 4 crosshair lines: top, bottom, left, right
            string[] names = { "Top", "Bottom", "Left", "Right" };
            for (int i = 0; i < 4; i++)
            {
                GameObject lineObj = new GameObject($"CrosshairLine_{names[i]}");
                RectTransform rect = lineObj.AddComponent<RectTransform>();
                rect.SetParent(containerRect);
                Image img = lineObj.AddComponent<Image>();
                img.color = crosshairColor;

                crosshairLines[i] = rect;
                lineImages[i] = img;
            }

            // Create center dot
            GameObject dotObj = new GameObject("CrosshairDot");
            dotRect = dotObj.AddComponent<RectTransform>();
            dotRect.SetParent(containerRect);
            dotImage = dotObj.AddComponent<Image>();
            dotImage.color = crosshairColor;
            dotRect.gameObject.SetActive(showDot);

            UpdateCrosshair();
        }

        private void Update()
        {
            if (dynamicCrosshair)
            {
                UpdateDynamicGap();
            }
        }

        private void UpdateDynamicGap()
        {
            // Get weapon manager to check if firing
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            float targetGap = gap;

            if (weaponManager != null && weaponManager.IsFiring)
            {
                // Expand gap based on recoil
                float recoilMag = weaponManager.RecoilSystem.AimPunchAngle.magnitude;
                targetGap = gap + Mathf.Min(recoilMag * 0.5f, dynamicMaxGap);
            }

            currentDynamicGap = Mathf.Lerp(currentDynamicGap, targetGap, Time.deltaTime * dynamicSpeed);
            UpdateCrosshairPositions();
        }

        private void UpdateCrosshair()
        {
            if (crosshairLines[0] == null) return;
            UpdateCrosshairPositions();
            UpdateColors();
        }

        private void UpdateCrosshairPositions()
        {
            float effectiveGap = dynamicCrosshair ? currentDynamicGap : gap;
            float lineLength = size;
            float lineThickness = thickness;

            // Top line
            crosshairLines[0].anchorMin = crosshairLines[0].anchorMax = new Vector2(0.5f, 0.5f);
            crosshairLines[0].sizeDelta = new Vector2(lineThickness, lineLength);
            crosshairLines[0].anchoredPosition = new Vector2(0, effectiveGap + lineLength * 0.5f);

            // Bottom line
            crosshairLines[1].anchorMin = crosshairLines[1].anchorMax = new Vector2(0.5f, 0.5f);
            crosshairLines[1].sizeDelta = new Vector2(lineThickness, lineLength);
            crosshairLines[1].anchoredPosition = new Vector2(0, -(effectiveGap + lineLength * 0.5f));

            // Left line
            crosshairLines[2].anchorMin = crosshairLines[2].anchorMax = new Vector2(0.5f, 0.5f);
            crosshairLines[2].sizeDelta = new Vector2(lineLength, lineThickness);
            crosshairLines[2].anchoredPosition = new Vector2(-(effectiveGap + lineLength * 0.5f), 0);

            // Right line
            crosshairLines[3].anchorMin = crosshairLines[3].anchorMax = new Vector2(0.5f, 0.5f);
            crosshairLines[3].sizeDelta = new Vector2(lineLength, lineThickness);
            crosshairLines[3].anchoredPosition = new Vector2(effectiveGap + lineLength * 0.5f, 0);

            // Dot
            if (dotRect != null)
            {
                dotRect.anchorMin = dotRect.anchorMax = new Vector2(0.5f, 0.5f);
                dotRect.sizeDelta = new Vector2(lineThickness, lineThickness);
                dotRect.anchoredPosition = Vector2.zero;
            }
        }

        private void UpdateColors()
        {
            foreach (var img in lineImages)
            {
                if (img != null)
                    img.color = crosshairColor;
            }
            if (dotImage != null)
                dotImage.color = crosshairColor;
        }
    }
}
