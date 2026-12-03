using System.Collections.Generic;
using UnityEngine;

namespace DeforestTheForest.Audio
{
    public class AudioEventListener : MonoBehaviour
    {
        [Header("Channel")]
        [SerializeField] private AudioEventChannel audioChannel;

        [Header("Pooling")]
        [Tooltip("Number of reusable AudioSources created at startup for 2D/3D one-shot cues.")]
        [SerializeField] private int initialPoolSize = 12;

        [Header("Jungle Ambience (Optional)")]
        [Tooltip("Optional looping AudioSource for background jungle ambience.")]
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioClip ambienceLoopClip;
        [Range(0f, 1f)]
        [SerializeField] private float ambienceVolume = 0.35f;

        private readonly List<AudioSource> _pool = new List<AudioSource>();

        private void Awake()
        {
            for (int i = 0; i < initialPoolSize; i++)
            {
                _pool.Add(CreatePooledSource(i));
            }

            if (ambienceSource != null && ambienceLoopClip != null)
            {
                ambienceSource.clip = ambienceLoopClip;
                ambienceSource.loop = true;
                ambienceSource.volume = ambienceVolume;
                ambienceSource.spatialBlend = 0f;
                ambienceSource.Play();
            }
        }

        private void OnEnable()
        {
            if (audioChannel == null)
            {
                return;
            }

            audioChannel.OnPlayAtPointRequested += HandlePlayAtPoint;
            audioChannel.OnPlay2DRequested += HandlePlay2D;
        }

        private void OnDisable()
        {
            if (audioChannel == null)
            {
                return;
            }

            audioChannel.OnPlayAtPointRequested -= HandlePlayAtPoint;
            audioChannel.OnPlay2DRequested -= HandlePlay2D;
        }

        private void HandlePlayAtPoint(AudioCueDefinition cue, Vector3 position)
        {
            PlayInternal(cue, position, true);
        }

        private void HandlePlay2D(AudioCueDefinition cue)
        {
            PlayInternal(cue, Vector3.zero, false);
        }

        private void PlayInternal(AudioCueDefinition cue, Vector3 position, bool spatial)
        {
            AudioClip clip = cue.GetRandomClip();
            if (clip == null)
            {
                return;
            }

            AudioSource source = GetAvailableSource();
            source.transform.position = position;
            source.clip = clip;
            source.volume = cue.GetRandomVolume();
            source.pitch = cue.GetRandomPitch();
            source.spatialBlend = spatial ? cue.SpatialBlend : 0f;
            source.minDistance = cue.MinDistance;
            source.maxDistance = cue.MaxDistance;
            source.Play();
        }

        private AudioSource GetAvailableSource()
        {
            for (int i = 0; i < _pool.Count; i++)
            {
                if (!_pool[i].isPlaying)
                {
                    return _pool[i];
                }
            }

            AudioSource extra = CreatePooledSource(_pool.Count);
            _pool.Add(extra);
            return extra;
        }

        private AudioSource CreatePooledSource(int index)
        {
            GameObject child = new GameObject($"PooledAudioSource_{index}");
            child.transform.SetParent(transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            return source;
        }
    }
}
