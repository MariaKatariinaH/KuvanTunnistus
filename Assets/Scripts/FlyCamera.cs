using UnityEngine;

public class FlyCamera : MonoBehaviour
{
    [SerializeField] private float speed = 200f;
    [SerializeField] private float mouseSensitivity = 1f;

    private Vector3 prevMousePos = new Vector3(255, 255, 255);

    void Update()
    {
        // Hiiren liikkeen käsittely
        if (Input.GetMouseButtonDown(1))
        {
            prevMousePos = Input.mousePosition;
        }
        if (Input.GetMouseButton(1))
        {
            Vector3 mouseDelta = Input.mousePosition - prevMousePos;
            Vector3 newRotation = new Vector3(
                transform.eulerAngles.x - mouseDelta.y * mouseSensitivity,
                transform.eulerAngles.y + mouseDelta.x * mouseSensitivity,
                0);

            transform.eulerAngles = newRotation;
            prevMousePos = Input.mousePosition;
        }

        // Liikkuminen
        Vector3 newPos = ReadInputs();
        newPos = newPos * speed * Time.deltaTime;
        transform.Translate(newPos);
    }

    private Vector3 ReadInputs()
    {
        Vector3 velocity = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            velocity += new Vector3(0, 0, 1);
        }
        if (Input.GetKey(KeyCode.S))
        {
            velocity += new Vector3(0, 0, -1);
        }
        if (Input.GetKey(KeyCode.A))
        {
            velocity += new Vector3(-1, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            velocity += new Vector3(1, 0, 0);
        }

        return velocity;
    }
}
