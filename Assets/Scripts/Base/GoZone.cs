using UnityEngine;
using UnityEngine.SceneManagement;

public class GoZone : MonoBehaviour
{
    public string zoneName = "";
    public string zoneScene = "";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (PlayerProgress.GetSelectedZone() != zoneName)
        {
            Debug.Log($"This portal is for {zoneName}, but the selected zone is '{PlayerProgress.GetSelectedZone()}'.");
            return;
        }

        Debug.Log($"Traveling to {zoneName} at time {PlayerProgress.GetSelectedTime()}...");
        SceneManager.LoadScene(zoneScene);
    }
}