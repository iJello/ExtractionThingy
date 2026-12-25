using UnityEngine;

public class ZoneTimes : MonoBehaviour
{
    public GameObject dayLight;
    public GameObject nightLight;
    public  GameObject duskLight;
    public GameObject dawnLight;

    public Material daySkybox;
    public Material nightSkybox;
    public Material duskSkybox;
    public Material dawnSkybox;
    void Start()
    {
        int time = PlayerProgress.GetSelectedTime();
        
        dayLight.SetActive(false);
        nightLight.SetActive(false);
        duskLight.SetActive(false);
        dawnLight.SetActive(false);
        
        if (time == 0 || time == 1)
        {
            dayLight.SetActive(true);
            RenderSettings.skybox = daySkybox;
            RenderSettings.ambientIntensity = 1f;
        }
        else if (time == 2)
        {
            nightLight.SetActive(true);
            RenderSettings.skybox = nightSkybox;
            RenderSettings.ambientIntensity = 0.45f;
        }
        else if (time == 3)
        {
            duskLight.SetActive(true);
            RenderSettings.skybox = duskSkybox;
            RenderSettings.ambientIntensity = 0.6f;
        }
        else if (time == 4)
        {
            dawnLight.SetActive(true);
            RenderSettings.skybox = dawnSkybox;
            RenderSettings.ambientIntensity = 0.7f;
        }
    }
}
