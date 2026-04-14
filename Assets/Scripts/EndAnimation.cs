using UnityEngine;

public class AnimatorExitDetector : MonoBehaviour
{
    public Animator animator;
    public string stateName = "PortalExit"; // The state you want to watch
    private bool exitTriggered = false;

    void Update()
    {
        if (animator == null || exitTriggered) return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(stateName))
        {
            // normalizedTime >= 1 means the animation finished
            if (stateInfo.normalizedTime >= 1f)
            {
                exitTriggered = true;
                OnStateExit();
            }
        }
    }

    void OnStateExit()
    {
        Debug.Log("PortalExit animation finished. Animator can be disabled now.");
        animator.enabled = false;

        // Optional: re-enable physics or any other components
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = false; // regain physics control
    }
}