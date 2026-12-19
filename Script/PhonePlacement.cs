using UnityEngine;

public class PhonePlacement : MonoBehaviour
{
    public Camera arCamera;
    public GameObject escapeRoom;
    public float roomSize = 0.4f;

    private bool done = false;

    void LateUpdate()
    {
        if (done || !escapeRoom.activeInHierarchy) return;

        Transform room = escapeRoom.transform;
        room.localScale *= roomSize;

        Renderer floor = room.Find("Floor.001").GetComponent<Renderer>();
        Renderer door = room.Find("Passworddoor").GetComponent<Renderer>();
        Vector3 player = arCamera.transform.position;

        // Turn the room so that the central door is in front of the player
        Vector3 toDoor = Vector3.ProjectOnPlane(door.bounds.center - floor.bounds.center, Vector3.up);
        Vector3 forward = Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up);
        float angle = Vector3.SignedAngle(toDoor, forward, Vector3.up);
        room.RotateAround(floor.bounds.center, Vector3.up, angle);

        // Put the player in the middle, with the floor 1.4 m below the phone
        Vector3 move = player - floor.bounds.center;
        move.y = player.y - 1.4f - floor.bounds.max.y;
        room.position += move;

        done = true;
    }
}