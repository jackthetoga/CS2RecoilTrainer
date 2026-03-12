using UnityEngine;

namespace RecoilTrainer.Player
{
    /// <summary>
    /// Handles player input routing and state management.
    /// The player is stationary (training-focused), no movement.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private MouseLook mouseLook;

        private bool isSettingsOpen;

        public bool IsSettingsOpen => isSettingsOpen;

        public MouseLook MouseLook => mouseLook;

        private void Awake()
        {
            if (mouseLook == null)
                mouseLook = GetComponent<MouseLook>();
        }

        private void Update()
        {
            // Toggle settings panel with Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ToggleSettings();
            }
        }

        public void ToggleSettings()
        {
            isSettingsOpen = !isSettingsOpen;
            mouseLook.SetCursorLock(!isSettingsOpen);

            // Notify UI manager
            var uiManager = FindFirstObjectByType<UI.UIManager>();
            if (uiManager != null)
                uiManager.SetSettingsPanelVisible(isSettingsOpen);
        }
    }
}
