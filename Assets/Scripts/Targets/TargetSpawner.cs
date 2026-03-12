using UnityEngine;
using System.Collections.Generic;

namespace RecoilTrainer.Targets
{
    /// <summary>
    /// Handles spawning, positioning, and respawning of sphere targets.
    /// Manages wave-based and instant respawn logic.
    /// </summary>
    public class TargetSpawner : MonoBehaviour
    {
        [Header("Spawn Area")]
        [SerializeField] private float spawnAreaWidth = 8f;
        [SerializeField] private float spawnAreaHeight = 3f;
        [SerializeField] private float spawnDepth = 14f; // Distance from player
        [SerializeField] private float minHeight = 0.5f;

        [Header("Respawn")]
        [SerializeField] private float respawnDelay = 0.5f;

        private List<SphereTarget> spawnedTargets = new List<SphereTarget>();

        /// <summary>
        /// Spawn a sphere target at a random position within the spawn area.
        /// </summary>
        public SphereTarget SpawnTarget(TargetMovementType movement, float speed, float range, float size)
        {
            Vector3 position = GetRandomSpawnPosition();
            return SpawnTargetAt(position, movement, speed, range, size);
        }

        /// <summary>
        /// Spawn a sphere target at a specific position.
        /// </summary>
        public SphereTarget SpawnTargetAt(Vector3 position, TargetMovementType movement, float speed, float range, float size)
        {
            // Create sphere
            GameObject sphereObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphereObj.name = $"Target_{movement}";
            sphereObj.transform.position = position;
            sphereObj.transform.localScale = Vector3.one * (size * 2f);

            // Ensure collider is present for raycasting
            SphereCollider collider = sphereObj.GetComponent<SphereCollider>();
            if (collider == null)
                collider = sphereObj.AddComponent<SphereCollider>();

            // Add SphereTarget component
            SphereTarget target = sphereObj.AddComponent<SphereTarget>();
            target.Configure(movement, speed, range, size);

            // Subscribe to events
            target.OnDestroyed += OnTargetDestroyed;

            spawnedTargets.Add(target);
            return target;
        }

        /// <summary>
        /// Get a random position within the spawn area.
        /// </summary>
        public Vector3 GetRandomSpawnPosition()
        {
            float x = Random.Range(-spawnAreaWidth * 0.5f, spawnAreaWidth * 0.5f);
            float y = Random.Range(minHeight, minHeight + spawnAreaHeight);
            return new Vector3(x, y, spawnDepth);
        }

        /// <summary>
        /// Respawn a target at a new random position after a delay.
        /// </summary>
        private void OnTargetDestroyed(SphereTarget target)
        {
            StartCoroutine(RespawnAfterDelay(target));
        }

        private System.Collections.IEnumerator RespawnAfterDelay(SphereTarget target)
        {
            yield return new WaitForSeconds(respawnDelay);

            if (target != null)
            {
                Vector3 newPos = GetRandomSpawnPosition();
                target.Respawn(newPos);
            }
        }

        /// <summary>
        /// Remove all spawned targets.
        /// </summary>
        public void ClearAllTargets()
        {
            foreach (var target in spawnedTargets)
            {
                if (target != null)
                    Destroy(target.gameObject);
            }
            spawnedTargets.Clear();
        }

        /// <summary>
        /// Get all currently active targets.
        /// </summary>
        public List<SphereTarget> GetActiveTargets()
        {
            spawnedTargets.RemoveAll(t => t == null);
            return spawnedTargets;
        }

        public void SetSpawnDepth(float depth)
        {
            spawnDepth = depth;
        }
    }
}
