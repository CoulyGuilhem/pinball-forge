using UnityEngine;

public class Bumper : MonoBehaviour
{
    public float pushForce = 10f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Ball")
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 direction = collision.gameObject.transform.position - transform.position;
            direction.y = 0;
            direction.Normalize();
            rb.AddForce(direction * pushForce, ForceMode.Impulse);
        }
    }
}