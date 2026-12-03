using System;
using UnityEngine;

namespace DeforestTheForest.Audio
{
    [CreateAssetMenu(menuName = "Deforest The Forest/Audio/Audio Event Channel", fileName = "AudioEventChannel")]
    public class AudioEventChannel : ScriptableObject
    {
        public event Action<AudioCueDefinition, Vector3> OnPlayAtPointRequested;
        public event Action<AudioCueDefinition> OnPlay2DRequested;

        public void RaisePlayAtPoint(AudioCueDefinition cue, Vector3 worldPosition)
        {
            if (cue == null || !cue.HasClips)
            {
                return;
            }

            OnPlayAtPointRequested?.Invoke(cue, worldPosition);
        }

        public void RaisePlay2D(AudioCueDefinition cue)
        {
            if (cue == null || !cue.HasClips)
            {
                return;
            }

            OnPlay2DRequested?.Invoke(cue);
        }
    }
}
