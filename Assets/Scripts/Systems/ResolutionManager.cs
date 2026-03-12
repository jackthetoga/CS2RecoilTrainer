using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Handles screen resolution and display mode changes.
    /// </summary>
    public class ResolutionManager : MonoBehaviour
    {
        /// <summary>
        /// Common resolutions matching CS2's supported list.
        /// </summary>
        public static readonly Vector2Int[] CommonResolutions = new Vector2Int[]
        {
            new Vector2Int(1024, 768),   // 4:3
            new Vector2Int(1280, 960),   // 4:3
            new Vector2Int(1280, 1024),  // 5:4
            new Vector2Int(1366, 768),   // 16:9
            new Vector2Int(1440, 1080),  // 4:3
            new Vector2Int(1600, 900),   // 16:9
            new Vector2Int(1920, 1080),  // 16:9 (1080p)
            new Vector2Int(2560, 1440),  // 16:9 (1440p)
            new Vector2Int(3840, 2160),  // 16:9 (4K)
        };

        /// <summary>
        /// Apply a resolution and fullscreen mode.
        /// </summary>
        public void ApplyResolution(int width, int height, bool fullscreen)
        {
            FullScreenMode mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(width, height, mode);
            Debug.Log($"Resolution set to {width}x{height} {(fullscreen ? "Fullscreen" : "Windowed")}");
        }

        /// <summary>
        /// Get a formatted string for a resolution.
        /// </summary>
        public static string FormatResolution(Vector2Int res)
        {
            float aspect = (float)res.x / res.y;
            string aspectStr;
            if (Mathf.Abs(aspect - 4f / 3f) < 0.01f) aspectStr = "4:3";
            else if (Mathf.Abs(aspect - 16f / 9f) < 0.01f) aspectStr = "16:9";
            else if (Mathf.Abs(aspect - 5f / 4f) < 0.01f) aspectStr = "5:4";
            else if (Mathf.Abs(aspect - 16f / 10f) < 0.01f) aspectStr = "16:10";
            else aspectStr = $"{aspect:F2}";

            return $"{res.x}x{res.y} ({aspectStr})";
        }
    }
}
