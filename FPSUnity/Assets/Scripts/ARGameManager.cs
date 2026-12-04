using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ARGameManager : MonoBehaviour
{
    public static ARGameManager instance;

    public int numberOfDirtMoundsToSpawn;

    public List<Transform> activeDirtMounds;

    public GameObject aRZombiePrefab;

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
            Debug.Log("Game Started");
            StartCoroutine(SpawnZombies());
            hasStartedGame = true;
        }
        
    }

    IEnumerator SpawnZombies()
    {
        while (true)
        {
            yield return new WaitForSeconds(zombieSpawnInterval);

            int randomIndex = Random.Range(0, activeDirtMounds.Count);

            Transform moundToSpawnAt = activeDirtMounds[randomIndex];

            Instantiate(aRZombiePrefab, moundToSpawnAt.position, moundToSpawnAt.rotation);
        }
    }
}
