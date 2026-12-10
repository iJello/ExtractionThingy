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
            
            CameraMovement camMovement = other.GetComponentInChildren<CameraMovement>();
            if (camMovement != null) camMovement.enabled = false;
        }
    }
}