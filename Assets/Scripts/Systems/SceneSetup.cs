using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Programmatically creates the training room environment at startup.
    /// Builds floor, walls, ceiling, and target wall.
    /// Attach this to an empty GameObject in the scene.
    /// </summary>
    public class SceneSetup : MonoBehaviour
    {
        [Header("Room Dimensions")]
        [SerializeField] private float roomWidth = 12f;
        [SerializeField] private float roomHeight = 4f;
        [SerializeField] private float roomDepth = 30f;

        [Header("Wall Distance")]
        [SerializeField] private float defaultWallDistance = 15f;

        [Header("Colors")]
        [SerializeField] private Color floorColor = new Color(0.15f, 0.15f, 0.15f);
        [SerializeField] private Color wallColor = new Color(0.25f, 0.25f, 0.28f);
        [SerializeField] private Color ceilingColor = new Color(0.1f, 0.1f, 0.12f);
        [SerializeField] private Color targetWallColor = new Color(0.85f, 0.82f, 0.75f);

        [Header("Lighting")]
        [SerializeField] private float lightIntensity = 1.2f;

        private GameObject targetWall;

        public GameObject TargetWall => targetWall;
        public float WallDistance => defaultWallDistance;

        private void Awake()
        {
            BuildRoom();
            SetupLighting();
            SetupPlayer();
        }

        private void BuildRoom()
        {
            GameObject room = new GameObject("Room");

            // Floor
            GameObject floor = CreateQuad("Floor", room.transform,
                new Vector3(0, 0, roomDepth / 2f),
                Quaternion.Euler(90, 0, 0),
                new Vector3(roomWidth, roomDepth, 1),
                floorColor);

            // Ceiling
            CreateQuad("Ceiling", room.transform,
                new Vector3(0, roomHeight, roomDepth / 2f),
                Quaternion.Euler(-90, 0, 0),
                new Vector3(roomWidth, roomDepth, 1),
                ceilingColor);

            // Left wall
            CreateQuad("LeftWall", room.transform,
                new Vector3(-roomWidth / 2f, roomHeight / 2f, roomDepth / 2f),
                Quaternion.Euler(0, 90, 0),
                new Vector3(roomDepth, roomHeight, 1),
                wallColor);

            // Right wall
            CreateQuad("RightWall", room.transform,
                new Vector3(roomWidth / 2f, roomHeight / 2f, roomDepth / 2f),
                Quaternion.Euler(0, -90, 0),
                new Vector3(roomDepth, roomHeight, 1),
                wallColor);

            // Back wall (behind player)
            CreateQuad("BackWall", room.transform,
                new Vector3(0, roomHeight / 2f, 0),
                Quaternion.Euler(0, 0, 0),
                new Vector3(roomWidth, roomHeight, 1),
                wallColor);

            // Target wall (the wall the player shoots at)
            targetWall = CreateQuad("TargetWall", room.transform,
                new Vector3(0, roomHeight / 2f, defaultWallDistance),
                Quaternion.Euler(0, 180, 0),
                new Vector3(roomWidth, roomHeight, 1),
                targetWallColor);

            // Add a collider to the target wall for raycasting
            // The Quad already has a MeshCollider, but ensure it's there
            if (targetWall.GetComponent<Collider>() == null)
            {
                targetWall.AddComponent<MeshCollider>();
            }
            targetWall.tag = "TargetWall";
        }

        private GameObject CreateQuad(string name, Transform parent, Vector3 position, Quaternion rotation, Vector3 scale, Color color)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent);
            quad.transform.position = position;
            quad.transform.rotation = rotation;
            quad.transform.localScale = scale;

            Renderer renderer = quad.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (mat.shader.name == "Hidden/InternalErrorShader")
                mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            renderer.material = mat;

            return quad;
        }

        private void SetupLighting()
        {
            // Main directional light
            GameObject lightObj = new GameObject("MainLight");
            Light mainLight = lightObj.AddComponent<Light>();
            mainLight.type = LightType.Directional;
            mainLight.intensity = lightIntensity;
            mainLight.color = new Color(1f, 0.95f, 0.9f);
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);

            // Fill light from below
            GameObject fillObj = new GameObject("FillLight");
            Light fillLight = fillObj.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.intensity = lightIntensity * 0.3f;
            fillLight.color = new Color(0.7f, 0.8f, 1f);
            fillObj.transform.rotation = Quaternion.Euler(-30, 60, 0);

            // Point light near the target wall for visibility
            GameObject wallLightObj = new GameObject("WallLight");
            Light wallLight = wallLightObj.AddComponent<Light>();
            wallLight.type = LightType.Point;
            wallLight.intensity = 2f;
            wallLight.range = 20f;
            wallLight.color = Color.white;
            wallLightObj.transform.position = new Vector3(0, roomHeight - 0.5f, defaultWallDistance - 3f);
        }

        private void SetupPlayer()
        {
            // Find or create player object
            GameObject player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                player = new GameObject("Player");
                player.tag = "Player";
            }

            // Position player at standing height, facing the wall
            player.transform.position = new Vector3(0, 1.6f, 2f);
            player.transform.rotation = Quaternion.Euler(0, 0, 0);

            // Add camera if not present
            Camera cam = player.GetComponentInChildren<Camera>();
            if (cam == null)
            {
                GameObject camObj = new GameObject("PlayerCamera");
                camObj.transform.SetParent(player.transform);
                camObj.transform.localPosition = Vector3.zero;
                camObj.transform.localRotation = Quaternion.identity;
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 90f;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 100f;

            // Add MouseLook
            var mouseLook = player.GetComponent<Player.MouseLook>();
            if (mouseLook == null)
                mouseLook = player.AddComponent<Player.MouseLook>();

            // Add PlayerController
            var controller = player.GetComponent<Player.PlayerController>();
            if (controller == null)
                controller = player.AddComponent<Player.PlayerController>();
        }

        /// <summary>
        /// Moves the target wall to a new distance from the player.
        /// </summary>
        public void SetWallDistance(float distance)
        {
            if (targetWall != null)
            {
                Vector3 pos = targetWall.transform.position;
                pos.z = distance;
                targetWall.transform.position = pos;
            }
        }
    }
}
