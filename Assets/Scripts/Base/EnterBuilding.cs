using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBuilding : MonoBehaviour
{
    public string buildingID = "";
    public string insideBuildingScene = "";
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerProgress.currentBuildingInside = buildingID;
            
            SceneManager.LoadScene(insideBuildingScene);
        }
    }
}
