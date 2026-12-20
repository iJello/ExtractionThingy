using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitBuilding : MonoBehaviour
{
    public string baseSceneName = "";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(baseSceneName);
        }
    }
}