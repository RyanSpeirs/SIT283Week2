using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine;

public class RespawnOnFall : MonoBehaviour
{
    // sets the fall height limit possible before triggering respawn
    [SerializeField] private float fallThreshold = -5f;
    [SerializeField] private XRGrabInteractable grabInteractable;

    // remembers the original spawn location
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private Rigidbody rb;

    void Start()
    {
        //  gets the spawn data to remember
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // If its held it won't apply the respawn.
        if (grabInteractable != null && grabInteractable.isSelected) return;
        //  If its current position is below fall threshold, it will respawn 
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    //  sets the transform of the object to its spawn state and removes any velocity.
    //  This isn't recreating the object, its simply teleporting it back to its origin
    void Respawn()
    {
        transform.SetPositionAndRotation(spawnPosition, spawnRotation);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}