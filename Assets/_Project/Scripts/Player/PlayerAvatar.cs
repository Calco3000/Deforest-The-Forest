using UnityEngine;

namespace DeforestTheForest.Player
{
    /// <summary>
    /// Drives the visible character. Idle, walk and run come from the imported clips.
    /// </summary>
    public class PlayerAvatar : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private Animator animator;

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
    }
}
