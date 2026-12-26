using UnityEngine;

public class StoreHouse : MonoBehaviour
{
    public GameObject depotPanel;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            depotPanel.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            depotPanel.SetActive(false);
        }
    }
}