using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.VFX;
using UnityEngine.Rendering;


public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 1f;
    [SerializeField] private float force = 0.2f;
    [SerializeField] private float jumpForce = 1f;
    [SerializeField] private VisualEffect VFXDust;
    bool open = true;

    [Header("Cinemachine Control")]
    [SerializeField] private CinemachineCamera requiredCamera; // Only enable controls when this camera is active

    [Header("Animator Control")]
    [SerializeField] private Animator targetAnimator; // Animator to disable when camera is active

    private Rigidbody rb;
    private Camera cam;
    private Vector3 movementDir;
    private bool grounded;
    public CinemachineBrain brain;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        brain = cam.GetComponent<CinemachineBrain>();
        targetAnimator.enabled = true;
        grounded = false;
        Debug.Log(GraphicsSettings.currentRenderPipeline);

    }

    private void Update()
    {
        // Check if the required virtual camera is active
        if (requiredCamera != null && brain != null)
        {
            var activeCam = brain.ActiveVirtualCamera  as CinemachineCamera;

            if (activeCam == requiredCamera)
            {
                // Player can move
                HandleMovement();


                if(open == true)
                {
                    open = false;
                }
                else
                {
                    if(targetAnimator.enabled){
                        targetAnimator.enabled = false;
                    }
                }

                return; // Only run movement and animator logic when the camera is active
            }
            
        }
       

        // If the required camera is not active, skip movement
    }

    private void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        movementDir = (cam.transform.right * horizontalInput) + (cam.transform.forward * verticalInput);
        movementDir.y = 0f;
        movementDir.Normalize();

        // Jump
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }

        // Apply movement
        rb.AddForce(movementDir * speed * Time.deltaTime, ForceMode.Acceleration);
        VFXDust.SetVector3("CurrentVelocity",rb.linearVelocity);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Push") && collision.gameObject.GetComponent<Rigidbody>() != null)
        {
            collision.gameObject.GetComponent<Rigidbody>().AddForce(movementDir * force, ForceMode.Impulse);

            for (int i = 0; i < collision.contacts.Length; i++)
            {
                if ((collision.contacts[i].point - transform.position).y < 0)
                    grounded = true;
            }
        }

        if (collision.gameObject.CompareTag("Floor"))
        {
            for (int i = 0; i < collision.contacts.Length; i++)
            {
                if ((collision.contacts[i].point - transform.position).y < 0)
                    grounded = true;
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Push") && collision.gameObject.GetComponent<Rigidbody>() != null)
            collision.gameObject.GetComponent<Rigidbody>().AddForce(movementDir * force, ForceMode.Force);

        if (collision.gameObject.CompareTag("Floor"))
        {
            for (int i = 0; i < collision.contacts.Length; i++)
            {
                if ((collision.contacts[i].point - transform.position).y < 0)
                    grounded = true;

                VFXDust.gameObject.transform.position = collision.contacts[i].point;


            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Push") || collision.gameObject.CompareTag("Floor"))
        {
            grounded = false;
        }
    }
}