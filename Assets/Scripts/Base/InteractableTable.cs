using UnityEngine;

public class InteractableTable : MonoBehaviour
{
    public GameObject ui;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ui.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            CameraMovement cam = other.GetComponentInChildren<CameraMovement>();
            if (cam != null)
            {
                cam.enabled = false;
            }
        }
    }
}

