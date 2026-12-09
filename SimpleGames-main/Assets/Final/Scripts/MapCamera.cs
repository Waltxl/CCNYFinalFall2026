using UnityEngine;

public class MapCamera : MonoBehaviour
{
    public Camera PlayerCamera;
    public Camera MapCameraView;
    public MonoBehaviour PlayerMovement;
    private bool MapIsOpen = false;

    void Start()
    {
        PlayerCamera.enabled = true;
        MapCameraView.enabled = false;
    }
    void Update()
    {
        if (MapCollect.HasMap && Input.GetKeyDown(KeyCode.M))
        {
            MapIsOpen = !MapIsOpen;

            PlayerCamera.enabled = !MapIsOpen;
            MapCameraView.enabled = MapIsOpen;

            PlayerMovement.enabled = !MapIsOpen;
        }
    }
}
