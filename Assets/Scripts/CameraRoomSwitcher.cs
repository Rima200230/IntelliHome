using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera playerCamera;
    public Camera kitchenCamera;
    public Camera livingRoomCamera;
    public Camera toiletCamera;
    public Camera bedroomCamera;

    void Start()
    {
        ShowOnly(playerCamera); // Start with player camera
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            ShowOnly(kitchenCamera);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            ShowOnly(livingRoomCamera);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            ShowOnly(toiletCamera);
        if (Input.GetKeyDown(KeyCode.Alpha4))
            ShowOnly(bedroomCamera);
        if (Input.GetKeyDown(KeyCode.Escape))
            ShowOnly(playerCamera); // Return to player camera
    }

    void ShowOnly(Camera cam)
    {
        // Disable all cameras
        playerCamera.enabled = false;
        kitchenCamera.enabled = false;
        livingRoomCamera.enabled = false;
        toiletCamera.enabled = false;
        bedroomCamera.enabled = false;

        // Enable only selected one
        cam.enabled = true;
    }
}
