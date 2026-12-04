using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class ARManager : MonoBehaviour
{
    public static ARManager instance;

    public int numberOfDirtMoundsToSpawn;
    public List<Transform> activeDirtMounds;

    public GameObject arZombiePrefab;
    public float zombieSpawnInterval = 5f;
    bool hasStartedGame;

    private void Awake()
    {
        instance = this;
    }

    public void StartGame()
    {
        if (!hasStartedGame)
        {
            Debug.Log("Game Started!");
            hasStartedGame = true;
            StartCoroutine(SpawnZombies());
        }
    }
    IEnumerator SpawnZombies()
    {
        while (true)
        {
            yield return new WaitForSeconds(zombieSpawnInterval);

            int randomIndex = Random.Range(0, activeDirtMounds.Count);

            Transform mountToSpawnAt = activeDirtMounds[randomIndex];

            Instantiate(arZombiePrefab, mountToSpawnAt.position, Quaternion.identity);

        }
    }

}
