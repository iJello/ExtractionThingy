using UnityEngine;
using TMPro;

public class DepotPanel : MonoBehaviour
{
    public TextMeshProUGUI depotText;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        string output = "";
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
        {
            output += type + ": " + PlayerProgress.GetResource(type) + "\n";
        }
        depotText.text = output;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}