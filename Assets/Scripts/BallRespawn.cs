using UnityEngine;

public class BallRespawn : MonoBehaviour
{
    public Transform ball;
    public Vector3 spawnPosition = new Vector3(0, 2, 0);
    public BallLauncher launcher;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Ball")
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            other.transform.position = spawnPosition;
            launcher.ResetLauncher();
        }
    }
}