using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    [SerializeField] private GameObject beadPrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private float fireForce = 15f;
    [SerializeField] private Renderer barrelRenderer;
    [SerializeField] private Color defaultColour = Color.blue;
    [SerializeField] private float fireCooldown = 0.15f;
    private float nextFireTime;
   
    private Color currentColour;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grabInteractable.activated.AddListener(OnActivated);
    }

    void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnActivated);
    }

    void OnActivated(ActivateEventArgs args)
    {
        Fire();
    }

    void Fire()
{
    if (Time.time < nextFireTime) return;
    nextFireTime = Time.time + fireCooldown;

    GameObject bead = Instantiate(beadPrefab, muzzle.position, muzzle.rotation);
    bead.GetComponent<BeadProjectile>().Initialize(currentColour);
    Rigidbody rb = bead.GetComponent<Rigidbody>();
    rb.AddForce(muzzle.forward * fireForce, ForceMode.Impulse);
}

    public void SetColour(Color newColour)
    {
        currentColour = newColour;
        barrelRenderer.material.color = currentColour;
    }

}