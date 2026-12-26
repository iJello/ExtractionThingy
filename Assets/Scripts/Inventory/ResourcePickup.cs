using UnityEngine;

public class ResourcePickup : MonoBehaviour
{
    public ResourceType resourceType;
    public int amount = 1;
    
    public void Interact()
    {
        PlayerProgress.AddExpeditionResources(resourceType, amount);
        
        if (PickUpUI.instance != null)
        {
            PickUpUI.instance.ShowPopup(resourceType, amount);
        }
        
        Destroy(gameObject);
    }
}
