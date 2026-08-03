using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine;

public class RespawnOnFall : MonoBehaviour
{
    [SerializeField] private float fallThreshold = -5f;
    [SerializeField] private XRGrabInteractable grabInteractable;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private Rigidbody rb;

    void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (grabInteractable != null && grabInteractable.isSelected) return;
        
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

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