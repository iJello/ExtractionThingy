using UnityEngine;

public class CreatureSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] creatureLocations;
    [SerializeField] private GameObject[] creaturePrefabs;
    [SerializeField] private int spawnAmount;

    void Start()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            GameObject creatureLocation = creatureLocations[Random.Range(0, creatureLocations.Length)];
            GameObject creaturePrefab = creaturePrefabs[Random.Range(0, creaturePrefabs.Length)];
            Instantiate(creaturePrefab, creatureLocation.transform.position, creatureLocation.transform.rotation);
        }
    }
}
