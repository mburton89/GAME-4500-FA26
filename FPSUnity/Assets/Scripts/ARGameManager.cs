using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ARGameManager : MonoBehaviour
{
    public static ARGameManager instance;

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

        {
            Debug.Log("Game Started!");

            Instantiate(arZombiePrefab, activeDirtMounds[0].position, activeDirtMounds[0].rotation);

            hasStartedGame = true;
            StartCoroutine(SpawnZombies());
        }

    }

    IEnumerator SpawnZombies()
    {

        while(true)
        {
            yield return new WaitForSeconds(zombieSpawnInterval);

            int randomIndex = Random.Range(0, activeDirtMounds.Count);

            Transform moundToSpawnAt = activeDirtMounds[randomIndex];

            Instantiate(arZombiePrefab, moundToSpawnAt.position, Quaternion.identity); 
        }

    }

}
