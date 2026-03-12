using System;
using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.Weapon
{
    /// <summary>
    /// Orchestrates the firing loop, weapon switching, and coordinates
    /// all weapon subsystems (recoil, viewpunch, spread, impacts).
    /// </summary>
    public class WeaponManager : MonoBehaviour
    {
        [Header("Weapon Data")]
        [SerializeField] private string[] weaponIds = {
            "weapon_ak47", "weapon_m4a4", "weapon_m4a1s", "weapon_mac10", "weapon_mp9"
        };

        [Header("References")]
        [SerializeField] private RecoilSystem recoilSystem;
        [SerializeField] private ViewPunchController viewPunchController;
        [SerializeField] private SpreadCalculator spreadCalculator;

        private Player.MouseLook mouseLook;
        private FX.BulletImpactSystem impactSystem;

        // Loaded weapon data
        private Dictionary<string, WeaponData> loadedWeapons = new Dictionary<string, WeaponData>();
        private WeaponData currentWeapon;
        private int currentWeaponIndex;

        // Firing state
        private bool isFiring;
        private float fireTimer;
        private int bulletsInMagazine;
        private int totalShotsFired; // Total shots in current spray

        // Events
        public event Action<WeaponData> OnWeaponChanged;
        public event Action<int, int> OnAmmoChanged; // current, max
        public event Action OnSprayComplete;
        public event Action<Vector3, bool> OnBulletHit; // hitPoint, hitTarget

        public WeaponData CurrentWeapon => currentWeapon;
        public int CurrentWeaponIndex => currentWeaponIndex;
        public bool IsFiring => isFiring;
        public int BulletsRemaining => bulletsInMagazine;
        public int TotalShotsFired => totalShotsFired;
        public RecoilSystem RecoilSystem => recoilSystem;
        public ViewPunchController ViewPunchController => viewPunchController;
        public SpreadCalculator SpreadCalculator => spreadCalculator;

        private void Awake()
        {
            // Find or create subsystems
            if (recoilSystem == null) recoilSystem = GetComponent<RecoilSystem>();
            if (recoilSystem == null) recoilSystem = gameObject.AddComponent<RecoilSystem>();

            if (viewPunchController == null) viewPunchController = GetComponent<ViewPunchController>();
            if (viewPunchController == null) viewPunchController = gameObject.AddComponent<ViewPunchController>();

            if (spreadCalculator == null) spreadCalculator = GetComponent<SpreadCalculator>();
            if (spreadCalculator == null) spreadCalculator = gameObject.AddComponent<SpreadCalculator>();
        }

        private void Start()
        {
            mouseLook = FindFirstObjectByType<Player.MouseLook>();
            impactSystem = FindFirstObjectByType<FX.BulletImpactSystem>();

            // Load all weapon data
            LoadAllWeapons();

            // Equip first weapon
            if (weaponIds.Length > 0)
                SwitchWeapon(0);
        }

        private void LoadAllWeapons()
        {
            foreach (string id in weaponIds)
            {
                WeaponData data = WeaponDataLoader.LoadFromResources(id);
                if (data != null)
                {
                    loadedWeapons[id] = data;
                    Debug.Log($"Loaded weapon: {data.weaponName} ({data.magazineSize} rounds, {data.cycleTime}s cycle)");
                }
            }
        }

        private void Update()
        {
            HandleInput();
            HandleFiring();
        }

        private void HandleInput()
        {
            // Check if settings are open
            var playerController = FindFirstObjectByType<Player.PlayerController>();
            if (playerController != null && playerController.IsSettingsOpen)
                return;

            // Fire on mouse hold (LMB)
            if (Input.GetMouseButton(0))
            {
                if (!isFiring)
                    StartFiring();
            }
            else
            {
                if (isFiring)
                    StopFiring();
            }

            // Reset spray with R
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetSpray();
            }

            // Weapon switching with number keys
            for (int i = 0; i < Mathf.Min(weaponIds.Length, 9); i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SwitchWeapon(i);
                }
            }

            // Mouse wheel weapon switching
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f)
                SwitchWeapon((currentWeaponIndex + 1) % weaponIds.Length);
            else if (scroll < 0f)
                SwitchWeapon((currentWeaponIndex - 1 + weaponIds.Length) % weaponIds.Length);
        }

        private void HandleFiring()
        {
            if (!isFiring || currentWeapon == null) return;

            fireTimer += Time.deltaTime;

            while (fireTimer >= currentWeapon.cycleTime && bulletsInMagazine > 0)
            {
                fireTimer -= currentWeapon.cycleTime;
                FireBullet();
            }

            // Magazine empty
            if (bulletsInMagazine <= 0)
            {
                StopFiring();
                OnSprayComplete?.Invoke();
            }
        }

        private void StartFiring()
        {
            if (currentWeapon == null || bulletsInMagazine <= 0) return;

            isFiring = true;
            fireTimer = currentWeapon.cycleTime; // Fire immediately on first click
        }

        private void StopFiring()
        {
            isFiring = false;
            fireTimer = 0f;
            recoilSystem.OnStopFiring();
            spreadCalculator.OnStopFiring();

            if (totalShotsFired > 0)
                OnSprayComplete?.Invoke();
        }

        private void FireBullet()
        {
            if (currentWeapon == null || mouseLook == null) return;

            bulletsInMagazine--;
            totalShotsFired++;

            // 1. Get the recoil delta from spray table
            recoilSystem.OnShot();

            // 2. Calculate spread
            Vector2 spreadOffset = spreadCalculator.CalculateSpread();

            // 3. Calculate final bullet direction
            // Base aim = player's mouse aim direction
            Vector3 aimForward = mouseLook.GetAimForward();

            // Apply aim punch (recoil) to bullet direction
            Vector2 aimPunch = recoilSystem.AimPunchAngle;
            Quaternion punchRotation = Quaternion.Euler(aimPunch.x, aimPunch.y, 0f);

            // Apply spread
            Quaternion spreadRotation = Quaternion.Euler(spreadOffset.x, spreadOffset.y, 0f);

            Vector3 finalDirection = punchRotation * spreadRotation * aimForward;

            // 4. Apply view punch (visual only)
            Vector2 recoilDelta = currentWeapon.GetRecoilDelta(recoilSystem.CurrentBulletIndex - 1);
            viewPunchController.AddPunch(recoilDelta);

            // 5. Raycast
            Ray ray = new Ray(mouseLook.transform.position, finalDirection);
            bool hitTarget = false;
            Vector3 hitPoint = ray.GetPoint(100f);

            if (Physics.Raycast(ray, out RaycastHit hit, 200f))
            {
                hitPoint = hit.point;

                // Check if we hit a target sphere
                var sphereTarget = hit.collider.GetComponent<Targets.SphereTarget>();
                if (sphereTarget != null)
                {
                    sphereTarget.OnHit(hitPoint);
                    hitTarget = true;
                }

                // Spawn bullet impact decal
                if (impactSystem != null)
                {
                    impactSystem.SpawnImpact(hit.point, hit.normal, hit.collider.gameObject);
                }
            }

            OnBulletHit?.Invoke(hitPoint, hitTarget);
            OnAmmoChanged?.Invoke(bulletsInMagazine, currentWeapon.magazineSize);

            // 6. Play audio
            var audioManager = Systems.GameManager.Instance?.AudioManager;
            if (audioManager != null)
                audioManager.PlayFireSound(currentWeapon.weaponId);
        }

        /// <summary>
        /// Switch to a weapon by index.
        /// </summary>
        public void SwitchWeapon(int index)
        {
            if (index < 0 || index >= weaponIds.Length) return;

            string weaponId = weaponIds[index];
            if (!loadedWeapons.ContainsKey(weaponId))
            {
                Debug.LogError($"Weapon not loaded: {weaponId}");
                return;
            }

            StopFiring();
            currentWeaponIndex = index;
            currentWeapon = loadedWeapons[weaponId];

            // Update subsystems
            recoilSystem.SetWeapon(currentWeapon);
            spreadCalculator.SetWeapon(currentWeapon);
            viewPunchController.Reset();

            // Reset magazine
            bulletsInMagazine = currentWeapon.magazineSize;
            totalShotsFired = 0;

            OnWeaponChanged?.Invoke(currentWeapon);
            OnAmmoChanged?.Invoke(bulletsInMagazine, currentWeapon.magazineSize);

            Debug.Log($"Switched to: {currentWeapon.weaponName}");
        }

        /// <summary>
        /// Switch to a weapon by weapon ID string.
        /// </summary>
        public void SwitchWeapon(string weaponId)
        {
            int index = System.Array.IndexOf(weaponIds, weaponId);
            if (index >= 0)
                SwitchWeapon(index);
        }

        /// <summary>
        /// Reset the current spray - refill magazine and clear state.
        /// </summary>
        public void ResetSpray()
        {
            StopFiring();
            if (currentWeapon != null)
            {
                bulletsInMagazine = currentWeapon.magazineSize;
                totalShotsFired = 0;
            }
            recoilSystem.Reset();
            viewPunchController.Reset();
            spreadCalculator.Reset();

            // Clear bullet impacts
            if (impactSystem != null)
                impactSystem.ClearAllImpacts();

            OnAmmoChanged?.Invoke(bulletsInMagazine, currentWeapon?.magazineSize ?? 0);
        }

        /// <summary>
        /// Get all loaded weapon IDs.
        /// </summary>
        public string[] GetWeaponIds() => weaponIds;

        /// <summary>
        /// Get loaded weapon data by ID.
        /// </summary>
        public WeaponData GetWeaponData(string weaponId)
        {
            loadedWeapons.TryGetValue(weaponId, out WeaponData data);
            return data;
        }
    }
}
