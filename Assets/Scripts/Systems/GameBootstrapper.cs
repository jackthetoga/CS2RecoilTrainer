using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Bootstraps the entire game by creating all required GameObjects and components.
    /// Attach this single script to an empty GameObject in the scene.
    /// It will create everything else automatically.
    /// </summary>
    public class GameBootstrapper : MonoBehaviour
    {
        private void Awake()
        {
            Debug.Log("=== CS2 Recoil Trainer Starting ===");

            // 1. Game Manager
            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();

            // 2. Scene Setup (creates room, player, camera, lights)
            GameObject sceneObj = new GameObject("SceneSetup");
            sceneObj.AddComponent<SceneSetup>();

            // 3. Weapon System (on the player, found after scene setup)
            // Wait one frame for scene setup to complete
            StartCoroutine(LateInit());
        }

        private System.Collections.IEnumerator LateInit()
        {
            yield return null; // Wait for SceneSetup.Awake() to finish

            // Find player
            GameObject player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                Debug.LogError("Player not found after scene setup!");
                yield break;
            }

            // 3. Weapon Manager + subsystems on player
            if (player.GetComponent<Weapon.WeaponManager>() == null)
                player.AddComponent<Weapon.WeaponManager>();

            // 4. Weapon viewmodel
            if (player.GetComponentInChildren<Weapon.WeaponViewModel>() == null)
                player.AddComponent<Weapon.WeaponViewModel>();

            // 5. FX Systems
            GameObject fxObj = new GameObject("FXSystems");
            fxObj.AddComponent<FX.BulletImpactSystem>();
            fxObj.AddComponent<FX.TracerEffect>();

            // 6. Target System
            GameObject targetObj = new GameObject("TargetSystem");
            targetObj.AddComponent<Targets.TargetManager>();

            // 7. Systems
            GameObject systemsObj = new GameObject("Systems");
            systemsObj.AddComponent<AccuracyTracker>();
            systemsObj.AddComponent<AdaptiveTimeScaleController>();
            systemsObj.AddComponent<SprayPatternGuide>();

            // 8. UI
            GameObject uiObj = new GameObject("UIRoot");
            uiObj.AddComponent<UI.UIManager>();
            // WeaponSelector as separate canvas
            GameObject weaponSelObj = new GameObject("WeaponSelector");
            weaponSelObj.AddComponent<UI.WeaponSelector>();

            Debug.Log("=== All systems initialized ===");
            Debug.Log("Controls: LMB=Fire, R=Reset, 1-5=Weapons, ESC=Settings, ScrollWheel=Switch");
        }
    }
}
