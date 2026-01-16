using UnityEngine;

public class CustomGravity : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float gravityStrength = -15f; // custom gravity for this object

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // disable global gravity
    }

    void FixedUpdate()
    {
        rb.AddForce(new Vector3(0, gravityStrength, 0), ForceMode.Acceleration);
    }
}