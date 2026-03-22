using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public Key upKey = Key.W;
    public Key downKey = Key.S;
    public float speed = 8f;

    void Update()
    {
        float move = 0f;

        if (Keyboard.current[upKey].isPressed)
            move = 1f;
        else if (Keyboard.current[downKey].isPressed)
            move = -1f;

        transform.Translate(Vector3.up * move * speed * Time.deltaTime);
    }
}