using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Root game manager. Attach to a GameObject in the scene.
    /// Ensures all systems are initialized in the correct order.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References (auto-found if null)")]
        [SerializeField] private SceneSetup sceneSetup;
        [SerializeField] private SettingsManager settingsManager;
        [SerializeField] private TimeController timeController;
        [SerializeField] private AudioManager audioManager;

        public SceneSetup SceneSetup => sceneSetup;
        public SettingsManager SettingsManager => settingsManager;
        public TimeController TimeController => timeController;
        public AudioManager AudioManager => audioManager;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Auto-find or create systems
            if (sceneSetup == null) sceneSetup = FindOrCreate<SceneSetup>("SceneSetup");
            if (settingsManager == null) settingsManager = FindOrCreate<SettingsManager>("SettingsManager");
            if (timeController == null) timeController = FindOrCreate<TimeController>("TimeController");
            if (audioManager == null) audioManager = FindOrCreate<AudioManager>("AudioManager");

            Application.targetFrameRate = 300;
        }

        private T FindOrCreate<T>(string objName) where T : Component
        {
            T found = FindFirstObjectByType<T>();
            if (found != null) return found;

            GameObject obj = new GameObject(objName);
            obj.transform.SetParent(transform);
            return obj.AddComponent<T>();
        }
    }
}
