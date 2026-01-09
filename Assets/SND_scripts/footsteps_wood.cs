using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(CharacterController))]
public class Footsteps : MonoBehaviour
{
    [SerializeField]
    private EventReference footstepEvent;  // НЕ string, а EventReference

    private CharacterController _characterController;

    private float stepTimer = 0f;
    public float baseStepInterval = 0.5f;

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

        if (speed > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            float interval = baseStepInterval / speed;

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