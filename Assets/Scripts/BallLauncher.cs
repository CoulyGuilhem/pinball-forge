using UnityEngine;
using UnityEngine.InputSystem;

public class BallLauncher : MonoBehaviour
{
    public Rigidbody ball;
    public float launchForce = 15f;
    private bool launched = false;

    void Update()
    {
        if (!launched && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ball.AddForce(Vector3.forward * launchForce, ForceMode.Impulse);
            launched = true;
        }
    }

    public void ResetLauncher()
    {
        launched = false;
    }
}