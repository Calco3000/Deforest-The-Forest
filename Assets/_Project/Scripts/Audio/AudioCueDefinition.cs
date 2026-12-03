using UnityEngine;

namespace DeforestTheForest.Audio
{
    [CreateAssetMenu(menuName = "Deforest The Forest/Audio/Audio Cue", fileName = "AudioCue_New")]
    public class AudioCueDefinition : ScriptableObject
    {
        [Header("Clips")]
        [Tooltip("One clip is chosen at random each time this cue plays.")]
        [SerializeField] private AudioClip[] clips;

        [Header("Playback")]
        [SerializeField] private Vector2 volumeRange = new Vector2(0.85f, 1.0f);
        [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);
        [Range(0f, 1f)]
        [SerializeField] private float spatialBlend = 1f;
        [SerializeField] private float minDistance = 2f;
        [SerializeField] private float maxDistance = 30f;

        public float SpatialBlend => spatialBlend;
        public float MinDistance => minDistance;
        public float MaxDistance => maxDistance;

        public bool HasClips => clips != null && clips.Length > 0;

        public AudioClip GetRandomClip()
        {
            if (!HasClips)
            {
                return null;
            }

            return clips[UnityEngine.Random.Range(0, clips.Length)];
        }

        public float GetRandomVolume()
        {
            return UnityEngine.Random.Range(volumeRange.x, volumeRange.y);
        }

        public float GetRandomPitch()
        {
            return UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
        }
    }
}
