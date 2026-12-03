using UnityEngine;

public class CreatureSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] creatureLocations;
    [SerializeField] private GameObject[] creaturePrefabs;
    [SerializeField] private int spawnPerLocation;

    void Start()
    {
        foreach (GameObject location in creatureLocations)
        {
            for (int i = 0; i < spawnPerLocation; i++)
            {
                GameObject creaturePrefab = creaturePrefabs[Random.Range(0, creaturePrefabs.Length)];
                Instantiate(creaturePrefab, location.transform.position, location.transform.rotation);
            }
        }
    }
}