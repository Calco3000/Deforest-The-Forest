using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DeforestTheForest.Player;

namespace DeforestTheForest.UI
{
    /// <summary>
    /// Title card over a slow canopy orbit. Play eases the camera down to the player, then enables look and movement.
    /// </summary>
    public class RainforestIntro : MonoBehaviour
    {
        private enum Phase
        {
            Menu = 0,
            Flying = 1,
            Done = 2
        }

        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private Transform cameraRestParent;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private Terrain terrain;
        [SerializeField] private GameObject menuRoot;
        [SerializeField] private RectTransform playButtonRect;
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private CanvasGroup gameplayGroup;
        [SerializeField] private float flyDuration = 2.6f;
        [SerializeField] private float hudFadeDuration = 0.7f;
        [SerializeField] private Vector2 campCenter = new Vector2(3f, -6f);
        [SerializeField] private Vector3 gameplayCameraLocalPosition = new Vector3(0f, 0.06f, 0.02f);
        [SerializeField] private Vector3 gameplayCameraLocalEuler = Vector3.zero;

        private Phase _phase = Phase.Menu;
        private float _orbitAngle = 28f;

        public bool HandoffComplete => _phase == Phase.Done;

        private void Awake()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(BeginPlay);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }

            gameplayCameraLocalPosition = new Vector3(0f, 0.06f, 0.02f);
            gameplayCameraLocalEuler = Vector3.zero;
            if (viewCamera != null)
            {
                viewCamera.nearClipPlane = 0.12f;
            }

            if (gameplayGroup != null)
            {
                gameplayGroup.alpha = 0f;
                gameplayGroup.interactable = false;
                gameplayGroup.blocksRaycasts = false;
            }

            LockPlayer();
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(BeginPlay);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        private void Start()
        {
            if (viewCamera != null)
            {
                viewCamera.transform.SetParent(null, true);
            }

            LockPlayer();
            ApplyOrbit();
        }

        private void LateUpdate()
        {
            if (_phase != Phase.Menu)
            {
                return;
            }

            LockPlayer();
            _orbitAngle += 4.5f * Time.deltaTime;
            ApplyOrbit();
            PulsePlayButton();
        }

        public void BeginPlay()
        {
            if (_phase != Phase.Menu || viewCamera == null || cameraRestParent == null)
            {
                return;
            }

            _phase = Phase.Flying;
            if (menuRoot != null)
            {
                menuRoot.SetActive(false);
            }

            if (playButton != null)
            {
                playButton.interactable = false;
            }

            StartCoroutine(FlyToPlayer());
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator FlyToPlayer()
        {
            Transform cam = viewCamera.transform;
            Vector3 startPos = cam.position;
            Quaternion startRot = cam.rotation;
            float duration = Mathf.Max(0.4f, flyDuration);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = Smooth(Smooth(t));
                Vector3 endPos = cameraRestParent.TransformPoint(gameplayCameraLocalPosition);
                Quaternion endRot = cameraRestParent.rotation * Quaternion.Euler(gameplayCameraLocalEuler);
                Vector3 pos = Vector3.Lerp(startPos, endPos, eased);
                pos.y += Mathf.Sin(eased * Mathf.PI) * 12f;
                cam.position = pos;
                cam.rotation = Quaternion.Slerp(startRot, endRot, eased);
                yield return null;
            }

            cam.SetParent(cameraRestParent, false);
            cam.localPosition = gameplayCameraLocalPosition;
            cam.localRotation = Quaternion.Euler(gameplayCameraLocalEuler);
            if (viewCamera != null)
            {
                viewCamera.nearClipPlane = 0.12f;
            }

            _phase = Phase.Done;
            if (playerController != null)
            {
                playerController.SetInputLocked(false);
            }

            yield return FadeHud();
        }

        private IEnumerator FadeHud()
        {
            if (gameplayGroup == null)
            {
                yield break;
            }

            float duration = Mathf.Max(0.05f, hudFadeDuration);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                gameplayGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }

            gameplayGroup.alpha = 1f;
            gameplayGroup.interactable = true;
            gameplayGroup.blocksRaycasts = true;
        }

        private void ApplyOrbit()
        {
            if (viewCamera == null)
            {
                return;
            }

            Vector2 grove = new Vector2(58f, 22f);
            float radians = _orbitAngle * Mathf.Deg2Rad;
            float x = grove.x + Mathf.Sin(radians) * 34f;
            float z = grove.y + Mathf.Cos(radians) * 34f;
            float ground = SampleGround(x, z);
            float lookGround = SampleGround(grove.x, grove.y);
            Vector3 position = new Vector3(x, ground + 11f, z);
            Vector3 look = new Vector3(grove.x, lookGround + 6f, grove.y);
            Transform cam = viewCamera.transform;
            cam.position = position;
            cam.rotation = Quaternion.LookRotation((look - position).normalized, Vector3.up);
        }

        private float SampleGround(float x, float z)
        {
            if (terrain == null)
            {
                return 0f;
            }

            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }

        private void PulsePlayButton()
        {
            if (playButtonRect == null)
            {
                return;
            }

            float scale = 1f + Mathf.Sin(Time.unscaledTime * 2.2f) * 0.018f;
            playButtonRect.localScale = new Vector3(scale, scale, 1f);
        }

        private void LockPlayer()
        {
            if (playerController != null && _phase != Phase.Done)
            {
                playerController.SetInputLocked(true);
            }
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - 2f * t);
        }
    }
}
