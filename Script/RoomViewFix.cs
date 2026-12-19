using UnityEngine;

public class RoomViewFix : MonoBehaviour
{
    public Camera arCamera;
    public GameObject escapeRoom;
    public float roomScale = 1f;          // 1 = taille réelle de la salle
    public float floorBelowCamera = 1.4f; // distance téléphone -> sol (mètres)

    private bool done = false;

    void LateUpdate()
    {
        if (done || escapeRoom == null || arCamera == null) return;
        if (!escapeRoom.activeInHierarchy) return;

        Transform room = escapeRoom.transform;

        // Cherche le sol dans tous les enfants
        Renderer floor = null;
        foreach (Transform t in room.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Floor.001")
            {
                floor = t.GetComponent<Renderer>();
                break;
            }
        }
        if (floor == null)
        {
            Debug.LogWarning("RoomViewFix: Floor.001 not found");
            done = true;
            return;
        }

        // 1. Taille + salle bien verticale (on garde seulement la rotation Y)
        room.localScale = Vector3.one * roomScale;
        room.rotation = Quaternion.Euler(0f, room.eulerAngles.y, 0f);

        // 2. Caméra au centre de la salle, sol sous le téléphone
        Vector3 cam = arCamera.transform.position;
        Vector3 move = new Vector3(
            cam.x - floor.bounds.center.x,
            cam.y - floorBelowCamera - floor.bounds.max.y,
            cam.z - floor.bounds.center.z);
        room.position += move;

        done = true;
        Debug.Log("RoomViewFix applied");
    }
}