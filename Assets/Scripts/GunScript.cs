using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    //  fetches the bead for shooting
    [SerializeField] private GameObject beadPrefab;
    // Sets the spawn point to be at the very end of the barrel
    [SerializeField] private Transform muzzle;
    // Force when firing a bead
    [SerializeField] private float fireForce = 20f;
    // Caps the gun's fire rate
    [SerializeField] private float fireCooldown = 0.15f;
    private float nextFireTime;

    // We use barrel material to show the colour 
    [SerializeField] private Renderer barrelRenderer;
    // stores the current colour value
    private Color currentColour;
    // defaults it to blue on spawn
    [SerializeField] private Color defaultColour = Color.blue;
    // minimum darkness of the colour
    [SerializeField] private float minShadeValue = 0.05f;
    // maxmimum brightness of the colour
    [SerializeField] private float maxShadeValue = 1.5f;
    //  The step value of increaseing/decreasing
    [SerializeField] private float shadeStep = 0.03f;

    //  bindings for the buttons to tweak shading
    [SerializeField] private InputActionReference lightenAction;
    [SerializeField] private InputActionReference darkenAction;
    
    // Audio feedback
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireSound;
    
    // enables us to grab it
    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        SetColour(defaultColour);
    }

    // enables a few of these functions when picked up
    void OnEnable()
    {
        grabInteractable.activated.AddListener(OnActivated);
        lightenAction.action.Enable();
        darkenAction.action.Enable();
        lightenAction.action.performed += OnLightenPressed;
        darkenAction.action.performed += OnDarkenPressed;
    }

    // disables the functions when dropped
    void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnActivated);
        lightenAction.action.performed -= OnLightenPressed;
        darkenAction.action.performed -= OnDarkenPressed;
        lightenAction.action.Disable();
        darkenAction.action.Disable();
    }

    //  listens for input for shooting
    void OnActivated(ActivateEventArgs args)
    {
        Fire();
    }

    // The headline method, this checks to see if the cooldown is ready, spawns the bead at the muzzle,
    // slaps the barrel's colour on it adds the rigidbody, applies force to launch and then plays the  
    // the shot noise with some pitch variance to make it less repetitive
    void Fire()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;

        GameObject bead = Instantiate(beadPrefab, muzzle.position, muzzle.rotation);
        bead.GetComponent<BeadProjectile>().Initialize(currentColour);
        Rigidbody rb = bead.GetComponent<Rigidbody>();
        rb.AddForce(muzzle.forward * fireForce, ForceMode.Impulse);

        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(fireSound);
    }

    //  How we update the barrel colour
    public void SetColour(Color newColour)
    {
        currentColour = newColour;
        barrelRenderer.material.color = currentColour;
    }

    //  Sets the colour from the orb it makes contact with
    //  with some extra code here to let us adjust it by angle
    public void SetColourFromOrb(Color hueColour, float angleNormalized)
    {
        Color.RGBToHSV(hueColour, out float h, out float s, out _);
        float v = Mathf.Lerp(maxShadeValue, minShadeValue, angleNormalized);
        SetColour(Color.HSVToRGB(h, s, v));
    }

    //  this enables us to use the buttons to tweak the shade of the colour on the gun
    void OnLightenPressed(InputAction.CallbackContext ctx) => Lighten();
    void OnDarkenPressed(InputAction.CallbackContext ctx) => Darken();
    private void Lighten() => AdjustShade(shadeStep);
    private void Darken() => AdjustShade(-shadeStep);
    private void AdjustShade(float delta)
    {
        Color.RGBToHSV(currentColour, out float h, out float s, out float v);
        v = Mathf.Clamp01(v + delta);
        SetColour(Color.HSVToRGB(h, s, v));
    }

}