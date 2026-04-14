using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.VFX;



public class ImpactParticleController : MonoBehaviour
{
    public ParticleSystem impactParticlesPrefab;
    public float minForce = 2f;
    public float maxForce = 20f;

    [SerializeField] private VisualEffect LavaSplashVFX;


    [SerializeField] private PlayableDirector timeline;
    [SerializeField] private PlayableDirector Reversetimeline;

    private void OnCollisionEnter(Collision collision)
    {
        // Get collision force
        float force = collision.relativeVelocity.magnitude;

        if (force < minForce)
            return;

        // Get contact point
        ContactPoint contact = collision.contacts[0];
        Vector3 position = contact.point;
        Vector3 normal = contact.normal;

        // Spawn particles at collision point
        ParticleSystem particles = Instantiate(
            impactParticlesPrefab,
            position,
            Quaternion.LookRotation(normal)
        );

        // Adapt particle burst based on force
        var emission = particles.emission;
        float normalizedForce = Mathf.InverseLerp(minForce, maxForce, force);
        int burstCount = Mathf.RoundToInt(Mathf.Lerp(10, 60, normalizedForce));

        particles.Emit(burstCount);

        Destroy(particles.gameObject, 2f);
    }


    private void OnTriggerEnter(Collider other)
    {
        // Only respond to the trigger named "EndCamTrigger"
        if (other.name == "EndCamTrigger")
        {
            GameObject.Find("Player").GetComponent<Rigidbody>().isKinematic=true; 
            LavaSplashVFX.gameObject.transform.position = transform.position + Vector3.up;

            if (timeline != null)
            {
                timeline.Play();
            }
            else
            {
                Debug.LogWarning("PlayableDirector is not assigned!");
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        // Only respond to the trigger named "EndCamTrigger"
        if (other.name == "EndCamTrigger")
        {
            GetComponent<Rigidbody>().isKinematic = true; 

        if (Reversetimeline != null)
            {
                //Reversetimeline.Play();
            }
            else
            {
                Debug.LogWarning("PlayableDirector is not assigned!");
            }
        }
    }
}