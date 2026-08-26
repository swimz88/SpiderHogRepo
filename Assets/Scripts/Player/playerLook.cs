using UnityEngine;

public class playerLook : MonoBehaviour
{
    [Header("Mouse Look")]
    public float mouseSensitivity = 800f;
    private float lookDelay = 0.1f;

    [Header("References")]
    public Transform playerBody;
    private float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // locks player cursor to center of game window
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (lookDelay > 0f)
        {
            lookDelay -= Time.deltaTime;
            Input.GetAxis("Mouse X");
            Input.GetAxis("Mouse Y");

            return;
        }
        
        // gets mouse movements
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // looking up or down rotates the camera
        xRotation -= mouseY;

        // prevents the player from looking too far up or down
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // looking left or right rotates the actual player
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
