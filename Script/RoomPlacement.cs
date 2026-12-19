
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class RoomPlacement : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject escapeRoom;

    private bool roomPlaced = false;
    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        escapeRoom.SetActive(false);
    }

    void Update()
    {
        if (roomPlaced) return;

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;

        Vector2 position = pointer.position.ReadValue();

        if (raycastManager.Raycast(position, hits, TrackableType.PlaneWithinPolygon))
        {
            escapeRoom.transform.position = hits[0].pose.position;
        }
        else
        {
            // No surface found: 2.5 m in front of the player, 1.2 m below the phone
            Transform view = Camera.main.transform;
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.ProjectOnPlane(view.up, Vector3.up);

            escapeRoom.transform.position =
                view.position + forward.normalized * 2.5f + Vector3.down * 1.2f;
        }

        escapeRoom.SetActive(true);
        roomPlaced = true;
        Debug.Log("Escape Room placed successfully!");
    }
}