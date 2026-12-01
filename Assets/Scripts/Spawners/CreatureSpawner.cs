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
            GameObject location = creatureLocations[Random.Range(0, creatureLocations.Length)];
            GameObject creature = creaturePrefabs[Random.Range(0, creaturePrefabs.Length)];
            Instantiate(creature, location.transform.position, location.transform.rotation);
        }
    }
}