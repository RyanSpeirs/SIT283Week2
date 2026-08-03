using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ResetButton : MonoBehaviour
{
    private XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnPoked);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnPoked);
    }

    void OnPoked(SelectEnterEventArgs args)
    {
        ClearAllBeads();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bead"))
        {
            ClearAllBeads();
        }
    }

    void ClearAllBeads()
    {
        foreach (BeadProjectile bead in FindObjectsByType<BeadProjectile>(FindObjectsSortMode.None))
        {
            Destroy(bead.gameObject);
        }
    }
}
