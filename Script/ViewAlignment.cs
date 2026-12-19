using UnityEngine;

public class ViewAlignment : MonoBehaviour
{
    public Camera arCamera;
    public GameObject escapeRoom;

    private bool aligned = false;

    void LateUpdate()
    {
        if (aligned || !escapeRoom.activeInHierarchy)
            return;

        Transform room = escapeRoom.transform;
        Transform view = room.Find("Camera.001");

        // Turn the room, keeping it upright
        float angle = arCamera.transform.eulerAngles.y - view.eulerAngles.y;
        room.RotateAround(view.position, Vector3.up, angle);

        // Move the Blender viewpoint onto the AR camera
        room.position += arCamera.transform.position - view.position;

        aligned = true;
    }
}