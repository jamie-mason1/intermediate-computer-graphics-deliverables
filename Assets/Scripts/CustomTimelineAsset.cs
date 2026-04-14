using UnityEngine;
using Unity.Cinemachine; // new namespace for Cinemachine 3.x
using System.Collections.Generic;

[System.Serializable]
public class CameraClip
{
    public string name;                            // Optional, just for inspector labeling
    public CinemachineVirtualCamera virtualCamera; // Virtual camera for this clip
    public float duration = 2f;                     // How long this camera stays active
    public float blendToNext = 1f;                  // Blend time to next camera
    public AnimationCurve blendCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // Blend curve to next
}

[System.Serializable]

public class CustomTimelineController : MonoBehaviour
{
    [Header("Camera Sequence")]
    public List<CameraClip> clips = new List<CameraClip>();
    public bool loopSequence = false;

    private int currentIndex = 0;
    private float timer = 0f;
    private bool isBlending = false;
    private bool sequenceActive = false;

    private CinemachineBrain brain;

    void Awake()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();
        if (brain == null)
        {
            Debug.LogError("Main Camera must have a Cinemachine Brain!");
            enabled = false;
            return;
        }

        // Disable all cameras initially
        foreach (var clip in clips)
            if (clip.virtualCamera != null)
                clip.virtualCamera.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!sequenceActive || clips.Count == 0) return;

        timer += Time.deltaTime;

        CameraClip currentClip = clips[currentIndex];
        int nextIndex = currentIndex + 1 < clips.Count ? currentIndex + 1 : (loopSequence ? 0 : currentIndex);
        CameraClip nextClip = clips[nextIndex];

        // Start blend if timer exceeds duration
        if (!isBlending && timer >= currentClip.duration)
        {
            if (nextClip == currentClip) // End of sequence
            {
                sequenceActive = false;
                return;
            }

            isBlending = true;
            timer = 0f;

            nextClip.virtualCamera.gameObject.SetActive(true);
            currentClip.virtualCamera.Priority = 10;
            nextClip.virtualCamera.Priority = 11;
        }

        // Handle blending
        if (isBlending)
        {
            float t = Mathf.Clamp01(timer / currentClip.blendToNext);
            float easedT = currentClip.blendCurve.Evaluate(t);

            // Optional: here you could lerp additional parameters if desired

            if (timer >= currentClip.blendToNext)
            {
                // Finish blend
                currentClip.virtualCamera.gameObject.SetActive(false);
                currentClip.virtualCamera.Priority = 10;
                nextClip.virtualCamera.Priority = 10;

                currentIndex = nextIndex;
                timer = 0f;
                isBlending = false;

                if (!loopSequence && currentIndex == clips.Count - 1)
                    sequenceActive = false;
            }
        }
    }

    /// <summary>Start the sequence from a specific clip index.</summary>
    public void PlaySequence(int startIndex = 0)
    {
        if (clips.Count == 0) return;

        foreach (var clip in clips)
            if (clip.virtualCamera != null)
                clip.virtualCamera.gameObject.SetActive(false);

        currentIndex = Mathf.Clamp(startIndex, 0, clips.Count - 1);
        clips[currentIndex].virtualCamera.gameObject.SetActive(true);
        clips[currentIndex].virtualCamera.Priority = 10;

        timer = 0f;
        isBlending = false;
        sequenceActive = true;
    }

    /// <summary>Stop the sequence immediately.</summary>
    public void StopSequence()
    {
        sequenceActive = false;
        foreach (var clip in clips)
            if (clip.virtualCamera != null)
                clip.virtualCamera.gameObject.SetActive(false);
    }
}