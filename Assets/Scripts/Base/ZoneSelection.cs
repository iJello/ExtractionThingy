using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZoneSelection : MonoBehaviour
{
    //Zone buttons
    public Button grasslandsButton;
    public Button forestButton;
    public Button badlandsButton;
    public Button winterButton;
    
    //Time buttons
    public Button dayButton;
    public Button nightButton;
    public Button duskButton;
    public Button dawnButton;
    
    public TextMeshProUGUI statusText;

    // Runs every time the UI Canvas is turned on
    void OnEnable()
    {
        int ccTier = PlayerProgress.GetTier("CommandCenter");
        int barracksTier = PlayerProgress.GetTier("Barracks");
        
        if (ccTier >= 1)
        {
            grasslandsButton.interactable = true;
        }
        else
        {
            grasslandsButton.interactable = false;
        }

        if (ccTier >= 2)
        {
            forestButton.interactable = true;
        }
        else
        {
            forestButton.interactable = false;
        }

        if (ccTier >= 3)
        {
            badlandsButton.interactable = true;
        }
        else
        {
            badlandsButton.interactable = false;
        }

        if (ccTier >= 4)
        {
            winterButton.interactable = true;
        }
        else
        {
            winterButton.interactable = false;
        }
        
        dayButton.interactable = true;

        if (barracksTier >= 2)
        {
            nightButton.interactable = true;
        }
        else
        {
            nightButton.interactable = false;
        }

        if (barracksTier >= 3)
        {
            dawnButton.interactable = true;
            duskButton.interactable = true;
        }
        else
        {
            dawnButton.interactable = false;
            duskButton.interactable = false;
        }
        
        Refresh();
    }
    
    public void SelectZone(string zone)
    {
        PlayerProgress.SetSelectedZone(zone);
        Refresh();
    }

    public void SelectTime(int time)
    {
        PlayerProgress.SetSelectedTime(time);
        Refresh();
    }

    public void CloseUI()
    {
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            CameraMovement cam = player.GetComponentInChildren<CameraMovement>();
            if (cam != null)
            {
                cam.enabled = true;
            }
        }
    }

    void Refresh()
    {
        string zone = PlayerProgress.GetSelectedZone();

        if (string.IsNullOrEmpty(zone))
        {
            zone = "None";
        }

        int time = PlayerProgress.GetSelectedTime();
        string timeName;

        if (time == 1)
        {
            timeName = "Day";
        }
        else if (time == 2)
        {
            timeName = "Night";
        }
        else if (time == 3)
        {
            timeName = "Dusk";
        }
        else
        {
            timeName = "Dawn";
        }
        
        statusText.text = $"Zone: {zone}\nTime: {timeName}";
    }
}