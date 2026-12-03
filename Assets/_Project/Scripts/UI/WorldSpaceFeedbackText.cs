using TMPro;
using UnityEngine;

namespace DeforestTheForest.UI
{
    public class WorldSpaceFeedbackText : MonoBehaviour
    {
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private float floatSpeed = 1.1f;
        [SerializeField] private float lifetime = 1.4f;

        private float _elapsed;
        private Color _initialColor;
        private Camera _cachedCamera;

        private void Awake()
        {
            if (labelText == null)
            {
                labelText = GetComponentInChildren<TMP_Text>();
            }

            if (labelText != null)
            {
                _initialColor = labelText.color;
            }

            _cachedCamera = Camera.main;
        }

        public void Initialize(string text, Color? overrideColor = null)
        {
            if (labelText == null)
            {
                return;
            }

            labelText.text = text;
            if (overrideColor.HasValue)
            {
                _initialColor = overrideColor.Value;
                labelText.color = _initialColor;
            }
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

            if (_cachedCamera == null)
            {
                _cachedCamera = Camera.main;
            }

            if (_cachedCamera != null)
            {
                transform.rotation = Quaternion.LookRotation(transform.position - _cachedCamera.transform.position);
            }

            if (labelText != null && lifetime > 0f)
            {
                float alpha = 1f - Mathf.Clamp01(_elapsed / lifetime);
                Color c = _initialColor;
                c.a = alpha;
                labelText.color = c;
            }

            if (_elapsed >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
