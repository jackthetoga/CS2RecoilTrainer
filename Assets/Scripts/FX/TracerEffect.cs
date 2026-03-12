using UnityEngine;

namespace RecoilTrainer.FX
{
    /// <summary>
    /// Optional bullet tracer line effect.
    /// Shows a brief line from the weapon to the impact point.
    /// </summary>
    public class TracerEffect : MonoBehaviour
    {
        [Header("Tracer Settings")]
        [SerializeField] private bool tracersEnabled = false;
        [SerializeField] private float tracerDuration = 0.05f;
        [SerializeField] private float tracerWidth = 0.005f;
        [SerializeField] private Color tracerColor = new Color(1f, 0.9f, 0.5f, 0.8f);

        [Header("Pool")]
        [SerializeField] private int poolSize = 30;

        private LineRenderer[] tracerPool;
        private float[] tracerTimers;
        private int poolIndex;

        public bool TracersEnabled
        {
            get => tracersEnabled;
            set => tracersEnabled = value;
        }

        private void Awake()
        {
            InitializePool();
        }

        private void InitializePool()
        {
            tracerPool = new LineRenderer[poolSize];
            tracerTimers = new float[poolSize];

            Material tracerMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            if (tracerMat.shader.name == "Hidden/InternalErrorShader")
                tracerMat = new Material(Shader.Find("Unlit/Color"));
            tracerMat.color = tracerColor;

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = new GameObject($"Tracer_{i}");
                obj.transform.SetParent(transform);

                LineRenderer lr = obj.AddComponent<LineRenderer>();
                lr.material = tracerMat;
                lr.startWidth = tracerWidth;
                lr.endWidth = tracerWidth * 0.5f;
                lr.positionCount = 2;
                lr.startColor = tracerColor;
                lr.endColor = new Color(tracerColor.r, tracerColor.g, tracerColor.b, 0.2f);
                lr.enabled = false;

                tracerPool[i] = lr;
                tracerTimers[i] = 0f;
            }
        }

        private void Update()
        {
            // Fade out tracers
            for (int i = 0; i < poolSize; i++)
            {
                if (tracerPool[i].enabled)
                {
                    tracerTimers[i] -= Time.deltaTime;
                    if (tracerTimers[i] <= 0f)
                    {
                        tracerPool[i].enabled = false;
                    }
                }
            }
        }

        /// <summary>
        /// Spawn a tracer from origin to target.
        /// </summary>
        public void SpawnTracer(Vector3 origin, Vector3 target)
        {
            if (!tracersEnabled) return;

            LineRenderer lr = tracerPool[poolIndex];
            lr.SetPosition(0, origin);
            lr.SetPosition(1, target);
            lr.enabled = true;
            tracerTimers[poolIndex] = tracerDuration;

            poolIndex = (poolIndex + 1) % poolSize;
        }
    }
}
