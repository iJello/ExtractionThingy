using UnityEngine;
using TMPro;

public class ResourceHUD : MonoBehaviour
{
    public TextMeshProUGUI hudText;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (hudText == null)
        {
            return;
        } 

        hudText.text = $"Wood: {PlayerProgress.GetResource(ResourceType.Wood)}\n" + $"Stone: {PlayerProgress.GetResource(ResourceType.Stone)}\n" + $"ScrapMetal: {PlayerProgress.GetResource(ResourceType.ScrapMetal)}\n" + $"Gold: {PlayerProgress.GetResource(ResourceType.Gold)}";
    }
}