using UnityEngine;

public class InteractableTerminal : MonoBehaviour
{
    public GameObject upgradeCanvas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            upgradeCanvas.SetActive(true);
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