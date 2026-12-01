using UnityEngine;

public class CreatureSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] creatureLocations;
    [SerializeField] private GameObject[] creaturePrefabs;
    [SerializeField] private int spawnAmount;

    void Start()
    {
        GameObject[] availableLocations = (GameObject[])creatureLocations.Clone();
        
        for (int i = 0; i < availableLocations.Length; i++)
        {
            int randomIndex = Random.Range(i, availableLocations.Length);

            GameObject temp = availableLocations[i];
            availableLocations[i] = availableLocations[randomIndex];
            availableLocations[randomIndex] = temp;
        }
        
        int amountToSpawn = Mathf.Min(spawnAmount, availableLocations.Length);

        for (int i = 0; i < amountToSpawn; i++)
        {
            GameObject location = availableLocations[i];
            GameObject creature = creaturePrefabs[Random.Range(0, creaturePrefabs.Length)];
            Instantiate(creature, location.transform.position, location.transform.rotation);
        }
    }
}
