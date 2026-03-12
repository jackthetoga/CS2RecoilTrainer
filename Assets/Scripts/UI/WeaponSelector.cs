using UnityEngine;
using UnityEngine.UI;

namespace RecoilTrainer.UI
{
    /// <summary>
    /// Quick weapon selector bar that can be shown on the HUD.
    /// Shows weapon buttons with number key bindings.
    /// </summary>
    public class WeaponSelector : MonoBehaviour
    {
        private Canvas canvas;
        private GameObject selectorBar;
        private Image[] weaponHighlights;

        private void Awake()
        {
            CreateSelectorBar();
        }

        private void Start()
        {
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager != null)
            {
                weaponManager.OnWeaponChanged += OnWeaponChanged;
            }
        }

        private void CreateSelectorBar()
        {
            canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 55;
            }

            // Bar container at bottom center
            selectorBar = new GameObject("SelectorBar");
            selectorBar.transform.SetParent(transform);
            RectTransform barRect = selectorBar.AddComponent<RectTransform>();
            barRect.anchorMin = barRect.anchorMax = new Vector2(0.5f, 0f);
            barRect.anchoredPosition = new Vector2(0, 80);
            barRect.sizeDelta = new Vector2(500, 35);

            Image barBg = selectorBar.AddComponent<Image>();
            barBg.color = new Color(0, 0, 0, 0.3f);

            string[] names = { "1: AK-47", "2: M4A4", "3: M4A1-S", "4: MAC-10", "5: MP9" };
            weaponHighlights = new Image[names.Length];
            float btnWidth = 500f / names.Length;

            for (int i = 0; i < names.Length; i++)
            {
                int index = i;

                GameObject btnObj = new GameObject($"Weapon_{i}");
                btnObj.transform.SetParent(selectorBar.transform);

                Image highlight = btnObj.AddComponent<Image>();
                highlight.color = new Color(0.2f, 0.3f, 0.5f, 0.3f);
                weaponHighlights[i] = highlight;

                RectTransform btnRect = btnObj.GetComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0, 0);
                btnRect.anchorMax = new Vector2(0, 1);
                btnRect.anchoredPosition = new Vector2(i * btnWidth + btnWidth * 0.5f, 0);
                btnRect.sizeDelta = new Vector2(btnWidth - 4, 0);

                Button btn = btnObj.AddComponent<Button>();
                btn.targetGraphic = highlight;
                btn.onClick.AddListener(() =>
                {
                    var wm = FindFirstObjectByType<Weapon.WeaponManager>();
                    if (wm != null) wm.SwitchWeapon(index);
                });

                // Label
                GameObject textObj = new GameObject("Label");
                textObj.transform.SetParent(btnObj.transform);
                Text text = textObj.AddComponent<Text>();
                text.font = UIManager.DefaultFont;
                text.text = names[i];
                text.fontSize = 13;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = new Color(0.8f, 0.8f, 0.8f);

                RectTransform textRect = text.rectTransform;
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;
            }

            // Highlight first weapon
            if (weaponHighlights.Length > 0)
                weaponHighlights[0].color = new Color(0.3f, 0.5f, 0.8f, 0.6f);
        }

        private void OnWeaponChanged(Weapon.WeaponData weapon)
        {
            var weaponManager = FindFirstObjectByType<Weapon.WeaponManager>();
            if (weaponManager == null) return;

            int activeIndex = weaponManager.CurrentWeaponIndex;
            for (int i = 0; i < weaponHighlights.Length; i++)
            {
                if (weaponHighlights[i] != null)
                {
                    weaponHighlights[i].color = i == activeIndex
                        ? new Color(0.3f, 0.5f, 0.8f, 0.6f)
                        : new Color(0.2f, 0.3f, 0.5f, 0.2f);
                }
            }
        }
    }
}
