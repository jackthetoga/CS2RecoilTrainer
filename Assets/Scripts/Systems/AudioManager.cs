using System.Collections.Generic;
using UnityEngine;

namespace RecoilTrainer.Systems
{
    /// <summary>
    /// Manages weapon fire sounds and hit sounds.
    /// Generates procedural audio when no audio clips are provided.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Volume")]
        [SerializeField] private float masterVolume = 0.7f;
        [SerializeField] private float fireVolume = 0.5f;
        [SerializeField] private float hitVolume = 0.6f;

        private AudioSource fireSource;
        private AudioSource hitSource;
        private Dictionary<string, AudioClip> fireClips = new Dictionary<string, AudioClip>();

        private AudioClip defaultFireClip;
        private AudioClip hitClip;

        private void Awake()
        {
            // Create audio sources
            fireSource = gameObject.AddComponent<AudioSource>();
            fireSource.playOnAwake = false;
            fireSource.spatialBlend = 0f;
            fireSource.volume = fireVolume;

            hitSource = gameObject.AddComponent<AudioSource>();
            hitSource.playOnAwake = false;
            hitSource.spatialBlend = 0f;
            hitSource.volume = hitVolume;

            // Generate procedural audio clips
            GenerateProceduralClips();
        }

        /// <summary>
        /// Generate simple procedural fire and hit sounds.
        /// These are placeholder sounds; replace with real audio files for production.
        /// </summary>
        private void GenerateProceduralClips()
        {
            // Rifle fire sound - short burst of filtered noise
            defaultFireClip = GenerateFireSound(0.08f, 0.7f, 200f);

            // Hit sound - short ping
            hitClip = GenerateHitSound(0.05f, 0.5f, 1200f);

            // Per-weapon variations
            fireClips["weapon_ak47"] = GenerateFireSound(0.1f, 0.8f, 180f);
            fireClips["weapon_m4a4"] = GenerateFireSound(0.08f, 0.7f, 220f);
            fireClips["weapon_m4a1s"] = GenerateFireSound(0.07f, 0.5f, 250f);
            fireClips["weapon_mac10"] = GenerateFireSound(0.06f, 0.6f, 300f);
            fireClips["weapon_mp9"] = GenerateFireSound(0.05f, 0.55f, 320f);
        }

        private AudioClip GenerateFireSound(float duration, float volume, float lowPassFreq)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(duration * sampleRate);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 30f); // Fast decay

                // Mix of noise and low-frequency thump
                float noise = Random.Range(-1f, 1f);
                float thump = Mathf.Sin(2f * Mathf.PI * lowPassFreq * t) * Mathf.Exp(-t * 50f);

                samples[i] = (noise * 0.3f + thump * 0.7f) * envelope * volume;
            }

            AudioClip clip = AudioClip.Create("FireSound", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip GenerateHitSound(float duration, float volume, float frequency)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(duration * sampleRate);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 40f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }

            AudioClip clip = AudioClip.Create("HitSound", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>
        /// Play the fire sound for a specific weapon.
        /// </summary>
        public void PlayFireSound(string weaponId)
        {
            AudioClip clip;
            if (!fireClips.TryGetValue(weaponId, out clip))
                clip = defaultFireClip;

            if (clip != null && fireSource != null)
            {
                fireSource.pitch = Random.Range(0.95f, 1.05f); // Slight variation
                fireSource.PlayOneShot(clip, fireVolume * masterVolume);
            }
        }

        /// <summary>
        /// Play the target hit sound.
        /// </summary>
        public void PlayHitSound()
        {
            if (hitClip != null && hitSource != null)
            {
                hitSource.PlayOneShot(hitClip, hitVolume * masterVolume);
            }
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = masterVolume;
        }
    }
}
