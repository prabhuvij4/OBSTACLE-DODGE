using UnityEngine;

public class Dropper : MonoBehaviour
{
    // [SerializeField] float timeToWait = 5f;

    MeshRenderer myMeshRenderer;
    Rigidbody myRigidBody;

    void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigidBody = GetComponent<Rigidbody>();

        myMeshRenderer.enabled = false;
        myRigidBody.useGravity = false;
    }

    // void Update()
    // {
    //     if (Time.time > timeToWait)
    //     {
    //         Debug.Log("Lookout Below!");
    //         myMeshRenderer.enabled = true;
    //         myRigidBody.useGravity = true;
    //     }
    // }
}
