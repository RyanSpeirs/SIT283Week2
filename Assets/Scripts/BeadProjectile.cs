using UnityEngine;

public class BeadProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 10f;

    public Color colour {get; private set; }
    private Rigidbody rb;
    private float remainingLifetime;
    public bool isFrozen;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        remainingLifetime = lifetime;
    }

    void Update()
    {
        if (isFrozen) return;

        remainingLifetime -= Time.deltaTime;
        if(remainingLifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(Color newColour)
    {
        colour = newColour;
        GetComponent<Renderer>().material.color = newColour;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocker"))
        {
            Freeze();
        }
    }

    void Freeze()
    {
        isFrozen = true;
        rb.isKinematic = true;
    }
}