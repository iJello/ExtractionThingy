using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickUpUI : MonoBehaviour
{
    public static PickUpUI instance;

    [SerializeField] private GameObject popupPrefab;
    [SerializeField] private Transform popupParent;
    
    public Sprite woodIcon;
    public Sprite stoneIcon;
    public Sprite scrapMetalIcon;
    public Sprite goldIcon;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ShowPopup(ResourceType type, int amount)
    {
        GameObject popup = Instantiate(popupPrefab, popupParent);

        Image icon = popup.transform.Find("Icon").GetComponent<Image>();
        icon.sprite = GetIcon(type);

        popup.GetComponentInChildren<TMP_Text>().text = "+ " + amount + " " + type;

        Destroy(popup, 2f);
    }

    Sprite GetIcon(ResourceType type)
    {
        if (type == ResourceType.Wood)
        {
            return woodIcon;
        }
        else if (type == ResourceType.Stone)
        {
            return stoneIcon;
        }
        else if (type == ResourceType.ScrapMetal)
        {
            return scrapMetalIcon;
        }
        else
        {
            return goldIcon;
        }
    }
}