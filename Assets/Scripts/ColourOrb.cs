using UnityEngine;

public class ColourOrb : MonoBehaviour
{
    [SerializeField] private Renderer orbRenderer;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip touchSound;

    // when the bead gun contacts the orb, it will do some math
    // to change the shade colour applied to the barrel based
    // on the angle of the barrel, before applying the material
    // to the barrel and playing the sound effect
    void OnTriggerEnter(Collider other)
    {
        GunScript gun = other.GetComponentInParent<GunScript>();
        if (gun == null) return;

        Vector3 axis = transform.forward;
        Vector3 reference = transform.up; 
        Vector3 gunTwist = Vector3.ProjectOnPlane(other.transform.up, axis);

        float signedAngle = Vector3.SignedAngle(reference, gunTwist, axis);
        float normalized = (signedAngle + 180f) / 360f;
        gun.SetColourFromOrb(orbRenderer.sharedMaterial.color, normalized);

        audioSource.PlayOneShot(touchSound);
    }
}