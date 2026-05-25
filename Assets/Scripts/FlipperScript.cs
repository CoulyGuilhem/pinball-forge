using UnityEngine;
using UnityEngine.InputSystem;

public class FlipperController : MonoBehaviour
{
    public bool isLeft = true;
    public float rotationAngle = 30f;
    public float speed = 10f;

    private Quaternion restRotation;
    private Quaternion pressedRotation;

    void Start()
    {
        restRotation = transform.rotation;
        float direction = isLeft ? -1f : 1f;
		pressedRotation = Quaternion.Euler(0, rotationAngle * direction, 0) * restRotation;    }

    void Update()
    {
        bool pressed = isLeft
            ? Keyboard.current.leftArrowKey.isPressed
            : Keyboard.current.rightArrowKey.isPressed;

        Quaternion target = pressed ? pressedRotation : restRotation;
        transform.rotation = Quaternion.Lerp(transform.rotation, target, Time.deltaTime * speed);
    }
}