using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ResetButton : MonoBehaviour
{
    //  Audio feedback 
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip resetSound;

    //  Lets the button box be touch interactable
    private XRSimpleInteractable interactable;

    //  on awake it gets the XR Simple Interactable so we can use it
    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    //  adds the listen for interactable
    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnPoked);
    }

    //  removes the listen for interactable
    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnPoked);
    }

    //  If poked by a controller it will trigger the ClearAllBeads method
    void OnPoked(SelectEnterEventArgs args)
    {
        ClearAllBeads();
    }

    //  If a bead hits the reset button trigger the clear
    //  Note that if a bead is rolling on the ground and hits the box it will trigger
    // So will beads that bounce into it etc
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bead"))
        {
            ClearAllBeads();
        }
    }

    //  Destroys all beads in the scene.
    void ClearAllBeads()
    {
        //  loops through every bead and then destroys them
        foreach (BeadProjectile bead in FindObjectsByType<BeadProjectile>(FindObjectsSortMode.None))
        {
            Destroy(bead.gameObject);
        }

        //  Sound effect for feedback
        audioSource.PlayOneShot(resetSound);
    }
}
