using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    public Camera arCamera;
    public GameObject escapeRoom;
    public GameObject passwordDoor;
    public GameObject mission1Panel;
    public GameObject phishingDoor;
    public GameObject mission2Panel;
    public GameObject encryptionDoor;
    public GameObject mission3Panel;

    private bool roomWasVisible = false;

    void Start()
    {
        mission1Panel.SetActive(false);
        mission2Panel.SetActive(false);
        mission3Panel.SetActive(false);
    }

    void Update()
    {
        // Ignore the click that places the room
        if (!roomWasVisible)
        {
            roomWasVisible = escapeRoom.activeInHierarchy;
            return;
        }

        if (mission1Panel.activeSelf || mission2Panel.activeSelf || mission3Panel.activeSelf)
            return;

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
            return;

        Vector2 position = pointer.position.ReadValue();
        Ray ray = arCamera.ScreenPointToRay(position);
        Debug.Log("Click at " + position);

        if (IsClicked(ray, passwordDoor))
            mission1Panel.SetActive(true);
        else if (IsClicked(ray, phishingDoor) && !passwordDoor.activeSelf)
            mission2Panel.SetActive(true);
        else if (IsClicked(ray, encryptionDoor) && !phishingDoor.activeSelf)
            mission3Panel.SetActive(true);
        else
            Debug.Log("Under click: " + string.Join(", ", System.Array.ConvertAll(System.Array.FindAll(escapeRoom.GetComponentsInChildren<Renderer>(), r => r.bounds.IntersectRay(ray)), r => r.name)));
    }

    bool IsClicked(Ray ray, GameObject door)
    {
        if (!door.activeInHierarchy) return false;

        Renderer doorRenderer = door.GetComponentInChildren<Renderer>();
        return doorRenderer != null && doorRenderer.bounds.IntersectRay(ray);
    }
}