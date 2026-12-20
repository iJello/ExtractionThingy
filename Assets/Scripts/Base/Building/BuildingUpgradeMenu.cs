using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildingUpgradeMenu : MonoBehaviour
{
    public Button upgradeButton;
    public Button closeButton;
    public TextMeshProUGUI tierText;
    public GameObject uiPanel;
    
    public GameObject player; 

    private BuilderUpgrader upgrader;

    void Start()
    {
        upgrader = FindObjectOfType<BuilderUpgrader>();

        if (upgrader != null)
        {
            upgrader.buildingID = PlayerProgress.currentBuildingInside;
            RefreshDisplay();
        }
    }

    public void OnUpgradeClicked()
    {
        if (upgrader.BuyUpgrade())
        {
            RefreshDisplay();
        }
    }
    
    public void OnCloseClicked()
    {
        if (uiPanel != null) 
        {
            uiPanel.SetActive(false); 
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    
        CameraMovement camMovement = player.GetComponentInChildren<CameraMovement>();
        if (camMovement != null)
        {
            camMovement.enabled = true;
        }
    }

    void RefreshDisplay()
    {
        tierText.text = $"Current Tier: {upgrader.CurrentTier}";
        
        if (upgrader.IsMaxTier)
        {
            tierText.text += "MAX TIER REACHED";
            upgradeButton.interactable = false;
        }
        else
        {
            upgradeButton.interactable = true;
        }
    }
}