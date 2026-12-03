using UnityEngine;
using UnityEngine.Rendering;

namespace DeforestTheForest.Player
{
    /// <summary>
    /// Visible first-person body. The clips drive the legs; the right arm is posed so the axe stays in the hand.
    /// </summary>
    public class PlayerAvatar : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private Animator animator;

        private Transform _player;
        private Transform _upperArm;
        private Transform _foreArm;
        private Transform _hand;
        private bool _armed;

        private void Start()
        {
            _player = playerController != null ? playerController.transform : transform.parent;
            EnableShadows();
            _upperArm = FindBone("RightArm");
            _foreArm = FindBone("RightForeArm");
            _hand = FindBone("RightHand");
        }

        private void Update()
        {
            if (animator == null || playerController == null)
            {
                return;
            }

            bool moving = playerController.IsMoving && !playerController.IsInputLocked;
            animator.SetBool("Moving", moving);
            animator.SetBool("Sprinting", moving && playerController.IsSprinting);
        }

        private void LateUpdate()
        {
            if (!_armed)
            {
                PlaceToolInHand();
            }

            if (_upperArm == null || _foreArm == null || _hand == null || _player == null)
            {
                return;
            }

            Vector3 target = _player.TransformPoint(new Vector3(0.24f, 1.42f, 0.58f));
            Vector3 pole = _player.TransformPoint(new Vector3(0.55f, 1.15f, -0.05f));
            for (int i = 0; i < 8; i++)
            {
                BendToward(_foreArm, _hand, target);
                BendToward(_upperArm, _hand, target);
            }

            AimElbow(pole);
        }

        private void EnableShadows()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].shadowCastingMode = ShadowCastingMode.On;
                renderers[i].receiveShadows = true;
            }

            SkinnedMeshRenderer[] skinned = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < skinned.Length; i++)
            {
                skinned[i].updateWhenOffscreen = true;
            }

            if (QualitySettings.shadows == ShadowQuality.Disable)
            {
                QualitySettings.shadows = ShadowQuality.All;
            }

            if (QualitySettings.shadowDistance < 40f)
            {
                QualitySettings.shadowDistance = 50f;
            }
        }

        private void PlaceToolInHand()
        {
            if (_armed || _hand == null || _foreArm == null || _player == null)
            {
                return;
            }

            FirstPersonToolRig rig = _player.GetComponentInChildren<FirstPersonToolRig>(true);
            if (rig == null)
            {
                return;
            }

            Vector3 grip = _hand.position - _foreArm.position;
            if (grip.sqrMagnitude < 0.0001f)
            {
                return;
            }

            grip.Normalize();
            Transform rigTransform = rig.transform;
            Vector3 lossy = _hand.lossyScale;
            rigTransform.SetParent(_hand, false);
            rigTransform.localScale = new Vector3(
                1f / Mathf.Max(0.0001f, lossy.x),
                1f / Mathf.Max(0.0001f, lossy.y),
                1f / Mathf.Max(0.0001f, lossy.z));

            Vector3 blade = Vector3.ProjectOnPlane(_player.forward, grip);
            if (blade.sqrMagnitude < 0.0001f)
            {
                blade = Vector3.ProjectOnPlane(_player.right, grip);
            }

            blade.Normalize();
            Quaternion world = Quaternion.LookRotation(Vector3.Cross(blade, grip), grip);
            Vector3 worldPos = _hand.position - grip * 0.16f;
            rigTransform.localRotation = Quaternion.Inverse(_hand.rotation) * world;
            rigTransform.localPosition = _hand.InverseTransformPoint(worldPos);
            rig.SetRestPose(Vector3.zero, Quaternion.identity);
            _armed = true;
        }

        private static void BendToward(Transform bone, Transform end, Vector3 target)
        {
            Vector3 toEnd = end.position - bone.position;
            Vector3 toTarget = target - bone.position;
            if (toEnd.sqrMagnitude < 0.0001f || toTarget.sqrMagnitude < 0.0001f)
            {
                return;
            }

            bone.rotation = Quaternion.FromToRotation(toEnd, toTarget) * bone.rotation;
        }

        private void AimElbow(Vector3 pole)
        {
            Vector3 axis = _hand.position - _upperArm.position;
            if (axis.sqrMagnitude < 0.0001f)
            {
                return;
            }

            axis.Normalize();
            Vector3 current = Vector3.ProjectOnPlane(_foreArm.position - _upperArm.position, axis);
            Vector3 desired = Vector3.ProjectOnPlane(pole - _upperArm.position, axis);
            if (current.sqrMagnitude < 0.0001f || desired.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _upperArm.rotation = Quaternion.FromToRotation(current, desired) * _upperArm.rotation;
        }

        private Transform FindBone(string boneName)
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == boneName)
                {
                    return all[i];
                }
            }

            return null;
        }
    }
}

