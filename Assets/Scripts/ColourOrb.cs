using UnityEngine;

public class ColourOrb : MonoBehaviour
{
    [SerializeField] private Renderer orbRenderer;

    void OnTriggerEnter(Collider other)
    {
        GunScript gun = other.GetComponentInParent<GunScript>();
        if (gun != null)
        {
            gun.SetColour(orbRenderer.sharedMaterial.color);
        }
    }
}