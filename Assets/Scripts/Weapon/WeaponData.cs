using System;
using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// Runtime weapon data loaded from JSON files.
    /// Mirrors CS2's VData weapon properties for recoil, spread, and timing.
    /// </summary>
    [Serializable]
    public class WeaponData
    {
        public string weaponName;
        public string weaponId;
        public int magazineSize;

        [Tooltip("Time between shots in seconds")]
        public float cycleTime;

        public int recoilSeed;

        [Tooltip("Time for recoil to fully recover after stopping fire")]
        public float recoveryTime;

        [Tooltip("Base standing spread (inaccuracy at rest)")]
        public float spreadBase;

        [Tooltip("Additional spread added per shot while firing")]
        public float spreadFire;

        [Tooltip("Inaccuracy added while firing (combined with spread)")]
        public float inaccuracyFire;

        [Tooltip("Base recoil angle in degrees (direction of recoil)")]
        public float recoilAngle;

        [Tooltip("Variance in recoil angle per shot")]
        public float recoilAngleVariance;

        [Tooltip("Base recoil magnitude per shot")]
        public float recoilMagnitude;

        [Tooltip("Variance in recoil magnitude per shot")]
        public float recoilMagnitudeVariance;

        [Tooltip("Rate at which punch angle decays (linear component)")]
        public float punchAngleDecayRate;

        [Tooltip("Exponent for punch angle decay")]
        public float punchAngleDecayExponent;

        [Tooltip("Cumulative recoil offset per bullet (pitch = vertical, yaw = horizontal)")]
        public SprayEntry[] sprayTable;

        /// <summary>
        /// Gets the recoil delta for a specific bullet index.
        /// Returns the difference between this bullet's position and the previous one.
        /// </summary>
        public Vector2 GetRecoilDelta(int bulletIndex)
        {
            if (sprayTable == null || sprayTable.Length == 0)
                return Vector2.zero;

            bulletIndex = Mathf.Clamp(bulletIndex, 0, sprayTable.Length - 1);

            if (bulletIndex == 0)
                return new Vector2(sprayTable[0].pitch, sprayTable[0].yaw);

            return new Vector2(
                sprayTable[bulletIndex].pitch - sprayTable[bulletIndex - 1].pitch,
                sprayTable[bulletIndex].yaw - sprayTable[bulletIndex - 1].yaw
            );
        }

        /// <summary>
        /// Gets the cumulative recoil offset at a specific bullet index.
        /// </summary>
        public Vector2 GetCumulativeRecoil(int bulletIndex)
        {
            if (sprayTable == null || sprayTable.Length == 0)
                return Vector2.zero;

            bulletIndex = Mathf.Clamp(bulletIndex, 0, sprayTable.Length - 1);
            return new Vector2(sprayTable[bulletIndex].pitch, sprayTable[bulletIndex].yaw);
        }
    }

    [Serializable]
    public class SprayEntry
    {
        public float pitch;
        public float yaw;
    }

    /// <summary>
    /// Loads weapon data from JSON files in Resources or streaming assets.
    /// </summary>
    public static class WeaponDataLoader
    {
        /// <summary>
        /// Load a weapon data file from the Data/Weapons folder.
        /// Place JSON files in Assets/Resources/Data/Weapons/ for runtime loading,
        /// or in Assets/Data/Weapons/ and load via TextAsset references.
        /// </summary>
        public static WeaponData LoadFromJson(string json)
        {
            return JsonUtility.FromJson<WeaponData>(json);
        }

        /// <summary>
        /// Load weapon data from a TextAsset (drag JSON file in inspector).
        /// </summary>
        public static WeaponData LoadFromTextAsset(TextAsset textAsset)
        {
            if (textAsset == null)
            {
                Debug.LogError("WeaponDataLoader: TextAsset is null");
                return null;
            }
            return LoadFromJson(textAsset.text);
        }

        /// <summary>
        /// Load weapon data from Resources folder.
        /// File should be at Resources/Data/Weapons/{weaponId}.json
        /// </summary>
        public static WeaponData LoadFromResources(string weaponId)
        {
            string path = $"Data/Weapons/{weaponId}";
            TextAsset textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                Debug.LogError($"WeaponDataLoader: Could not find weapon data at Resources/{path}");
                return null;
            }
            return LoadFromJson(textAsset.text);
        }
    }
}
