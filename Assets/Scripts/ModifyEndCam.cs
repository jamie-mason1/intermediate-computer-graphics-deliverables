using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
[RequireComponent(typeof(CinemachineFollow))]
public class VelocityDrivenCinemachineOffset : MonoBehaviour
{
    [Header("Settings")]
    public float followDistance = 2f;    // Distance behind the target on XZ
    public float smoothTime = 0.15f;     // Smooth damping
    public float lockedY = 5f;           // Absolute Y height for the camera

    private CinemachineFollow followComp;
    private Vector3 smoothVel;

    void Awake()
    {
        followComp = GetComponent<CinemachineFollow>();
        if (followComp == null)
        {
            Debug.LogError("CinemachineFollow component missing!");
        }
    }

    void LateUpdate()
    {
        if (followComp == null) return;

        // Get the target from the attached CinemachineCamera
        CinemachineCamera cmCamera = GetComponent<CinemachineCamera>();
        if (cmCamera == null) return;

        Transform target = cmCamera.Follow;
        if (target == null) return;

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb == null) return;

        // XZ velocity
        Vector3 velXZ = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (velXZ.sqrMagnitude < 0.01f) return;

        // Desired XZ offset behind the target
        Vector3 desiredOffsetXZ = -velXZ.normalized * followDistance;

        // Only X/Z affect FollowOffset, keep Y = 0
        Vector3 targetOffset = new Vector3(desiredOffsetXZ.x, 0f, desiredOffsetXZ.z);
        followComp.FollowOffset = Vector3.SmoothDamp(followComp.FollowOffset, targetOffset, ref smoothVel, smoothTime);

        // LOCK CAMERA WORLD Y COMPLETELY
        Vector3 camPos = Camera.main.transform.position;
        camPos.y = lockedY;
        Camera.main.transform.position = camPos;
    }
}