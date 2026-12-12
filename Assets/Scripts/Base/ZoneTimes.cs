using UnityEngine;

public class ZoneTimes : MonoBehaviour
{
    public GameObject dayLight;
    public GameObject nightLight;
    public  GameObject dusk_DawnLight;
    
    void Start()
    {
        int barracksTier = PlayerProgress.GetTier("Barracks");
        
        dayLight.SetActive(false);
        nightLight.SetActive(false);
        dusk_DawnLight.SetActive(false);
        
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
            dusk_DawnLight.SetActive(true);
        }
    }
}
