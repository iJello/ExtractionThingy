using UnityEngine;
using UnityEngine.SceneManagement;

public class GoZone : MonoBehaviour
{
    public string zoneName = "";
    public string zoneScene = ""; 
    public int requiredCCTier = 1;

    void Start()
    {
        int currentTier = PlayerProgress.GetTier("CommandCenter");
        
        if (currentTier < requiredCCTier)
        {
            gameObject.SetActive(false); 
        }
    }
    
    void Update()
    {
        if (!gameObject.activeSelf)
        {
            if (PlayerProgress.GetTier("CommandCenter") >= requiredCCTier)
            {
                gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Traveling to {zoneName}...");
            SceneManager.LoadScene(zoneScene);
        }
    }
}