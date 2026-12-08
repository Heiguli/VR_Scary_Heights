
using UnityEngine;

public class ForcePush : Interactive
{
    public float pushForce = 10f;
    public float upwardForce = 0.3f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public new void Interact()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (rb == null || Camera.main == null)
            return;

        Vector3 direction = Camera.main.transform.forward;
        direction.y += upwardForce;

        rb.AddForce(
            direction.normalized * pushForce,
            ForceMode.Impulse
        );

        Debug.Log("Force push activated: " + gameObject.name);
    }

    [ContextMenu("Test Interaction")]
    void TestInteraction()
    {
        Interact();
    }
}
