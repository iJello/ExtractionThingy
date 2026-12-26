using UnityEngine;
using TMPro;

public class ResourceHUD : MonoBehaviour
{
    public TextMeshProUGUI hudText;

    void Update()
    {
        if (hudText == null)
        {
            return;
        }

        hudText.text = $"Wood: {PlayerProgress.GetExpeditionResource(ResourceType.Wood)}\n" + $"Stone: {PlayerProgress.GetExpeditionResource(ResourceType.Stone)}\n" + $"ScrapMetal: {PlayerProgress.GetExpeditionResource(ResourceType.ScrapMetal)}\n" + $"Gold: {PlayerProgress.GetExpeditionResource(ResourceType.Gold)}";
    }
}