using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(CharacterController))]
public class Footsteps : MonoBehaviour
{
    [SerializeField]
    private EventReference footstepEvent;  // НЕ string, а EventReference

    private CharacterController _characterController;

    private float stepTimer = 0f;
    [Tooltip("Base time between steps in seconds when moving at walk speed")]
    public float baseStepInterval = 0.5f;
    [Tooltip("Minimum time between steps (prevents too rapid steps at high speeds)")]
    public float minStepInterval = 0.2f;
    [Tooltip("Movement speed at which base step interval is used")]
    public float walkSpeed = 2.0f;

    private Vector3 lastPosition;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;
        float speed = movement.magnitude / Time.deltaTime;

        if (speed > 0.1f && _characterController.isGrounded)
        {
            // Calculate step interval based on speed
            float speedRatio = Mathf.Clamp01(speed / walkSpeed);
            float interval = Mathf.Lerp(baseStepInterval * 2f, baseStepInterval, speedRatio);
            interval = Mathf.Max(interval, minStepInterval);
            
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = interval;
            }
        }
        else
        {
            stepTimer = 0f;
        }

        lastPosition = transform.position;
    }

    private void PlayFootstep()
    {
        if (!footstepEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(footstepEvent, transform.position);
        }
        else
        {
            Debug.LogWarning("Footstep event not set in inspector!");
        }
    }
}