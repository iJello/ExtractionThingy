using UnityEngine;

public class ZoneTimes : MonoBehaviour
{
    public GameObject dayLight;
    public GameObject nightLight;
    public  GameObject duskLight;
    public GameObject dawnLight;
    
    void Start()
    {
        int barracksTier = PlayerProgress.GetTier("Barracks");
        
        dayLight.SetActive(false);
        nightLight.SetActive(false);
        duskLight.SetActive(false);
        dawnLight.SetActive(false);
        
        if (barracksTier == 0 || barracksTier == 1)
        {
            dayLight.SetActive(true);
        }
        else if (barracksTier == 2)
        {
            nightLight.SetActive(true);
        }
        else if (barracksTier == 3)
        {
            duskLight.SetActive(true);
        }
        else if (barracksTier == 4)
        {
            dawnLight.SetActive(true);
        }
    }
}
