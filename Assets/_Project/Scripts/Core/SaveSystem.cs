using System;
using UnityEngine;

namespace DeforestTheForest.Core
{
    /// <summary>
    /// Offline save/load stub. Persists nothing yet; Step later wires PlayerPrefs or a JSON file.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        [Header("Offline Save")]
        [Tooltip("Optional file name used when offline persistence is implemented.")]
        [SerializeField] private string saveFileName = "deforest_save.json";

        [Tooltip("When true, Awake attempts an offline load (no-op until persistence is implemented).")]
        [SerializeField] private bool loadOnAwake = true;

        public string SaveFileName => saveFileName;

        public event Action OnSaveCompleted;
        public event Action OnLoadCompleted;

        private void Awake()
        {
            if (loadOnAwake)
            {
                LoadOffline();
            }
        }

        /// <summary>Stub: writes no data yet. Raises <see cref="OnSaveCompleted"/> for listeners.</summary>
        public void SaveOffline()
        {
            Debug.Log($"[SaveSystem] Offline save stub invoked ({saveFileName}). Persistence not implemented.");
            OnSaveCompleted?.Invoke();
        }

        /// <summary>Stub: reads no data yet. Raises <see cref="OnLoadCompleted"/> for listeners.</summary>
        public void LoadOffline()
        {
            Debug.Log($"[SaveSystem] Offline load stub invoked ({saveFileName}). Persistence not implemented.");
            OnLoadCompleted?.Invoke();
        }

        /// <summary>Stub: clears nothing yet.</summary>
        public void ClearOfflineSave()
        {
            Debug.Log($"[SaveSystem] Offline clear stub invoked ({saveFileName}).");
        }
    }
}
