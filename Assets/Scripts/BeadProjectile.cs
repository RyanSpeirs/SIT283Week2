using UnityEngine;

public class BeadProjectile : MonoBehaviour
{
    // Lets us set a life time for beads t
    [SerializeField] private float lifetime = 10f;
    private float remainingLifetime;
    public Color colour {get; private set; }
    private Rigidbody rb;
    
    // Lets us freeze beads in place
    public bool isFrozen;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        remainingLifetime = lifetime;
    }

    void Update()
    {
        //  if the bead is stuck in space, nothing happens
        if (isFrozen) return;

        //  Lifetime decreases and at 0 the bead is deleted
        remainingLifetime -= Time.deltaTime;
        if(remainingLifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    // this tells it to get the colour when it spawns
    public void Initialize(Color newColour)
    {
        colour = newColour;
        GetComponent<Renderer>().material.color = newColour;
    }

    void OnCollisionEnter(Collision collision)
    {
        //  Anything with the "Blocker" tag will cause the bead to freeze in place
        if (collision.gameObject.CompareTag("Blocker"))
        {
            Freeze();
        }
    }

    //  The process to freeze beads in place
    void Freeze()
    {
        isFrozen = true;
        rb.isKinematic = true;
    }
}