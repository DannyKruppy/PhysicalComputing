
using UnityEngine;

public class DroppedObject : MonoBehaviour
{
    public enum ObjectType
    {
        Duck,
        Bomb
    }

    [Header("Object Settings")]
    [SerializeField] private ObjectType objectType;

    private CoconutGameManager gameManager;
    private GameObject fallIndicator;
    private Rigidbody rb;

    private bool resolved;

    private float fallSpeed;
    private float objectLifetime;
    private float lifetimeTimer;

    public ObjectType Type => objectType;

    // ==================================================
    // INITIALIZATION
    // ==================================================

    public void Initialize(
        CoconutGameManager manager,
        ObjectType type,
        GameObject indicator,
        float duckSpeed,
        float lifetime)
    {
        gameManager = manager;
        objectType = type;
        fallIndicator = indicator;

        fallSpeed = duckSpeed;
        objectLifetime = Mathf.Max(0.01f, lifetime);

        lifetimeTimer = 0f;
        resolved = false;

        rb = GetComponent<Rigidbody>();
    }

    // ==================================================
    // LIFETIME
    // ==================================================

    private void Update()
    {
        if (resolved)
            return;

        lifetimeTimer += Time.deltaTime;

        if (lifetimeTimer >= objectLifetime)
        {
            // An expired duck counts as missed.
            if (objectType == ObjectType.Duck)
            {
                if (gameManager != null)
                {
                    gameManager.RegisterMissedDuck();
                }
            }

            ResolveObject();
        }
    }

    // ==================================================
    // DUCK FALLING
    // ==================================================

    private void FixedUpdate()
    {
        if (resolved || objectType != ObjectType.Duck)
            return;

        if (rb != null && !rb.isKinematic)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = -fallSpeed;
            rb.linearVelocity = velocity;
        }
        else if (rb == null)
        {
            transform.position +=
                Vector3.down * fallSpeed * Time.fixedDeltaTime;
        }
    }

    // ==================================================
    // GROUND COLLISION
    // ==================================================

    private void OnCollisionEnter(Collision collision)
    {
        if (resolved)
            return;

        if (collision.collider.CompareTag("Floor"))
        {
            if (objectType == ObjectType.Duck)
            {
                if (gameManager != null)
                {
                    gameManager.RegisterMissedDuck();
                }
            }

            ResolveObject();
        }
    }

    // ==================================================
    // CATCHING
    // ==================================================

    public void ResolveCaught()
    {
        if (resolved)
            return;

        ResolveObject();
    }

    // ==================================================
    // CLEANUP
    // ==================================================

    public void ForceDespawn()
    {
        ResolveObject();
    }

    private void ResolveObject()
    {
        if (resolved)
            return;

        resolved = true;

        if (fallIndicator != null)
        {
            Destroy(fallIndicator);
            fallIndicator = null;
        }

        if (gameManager != null)
        {
            gameManager.RegisterObjectDespawned(this);
        }

        Destroy(gameObject);
    }
}
