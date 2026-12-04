
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ARMiniGameManager : MonoBehaviour
{
    public static ARMiniGameManager instance;

    [Header("Dirt Mounds")]
    public int dirtMoundsToSpawn;
    public List<Transform> dirtMounds;

    [Header("Zombie Spawning")]
    public GameObject arZombiePrefab;
    public float zombieSpawnInterval = 5f;

    private void Awake()
    {
        instance = this;
    }

    public void StartGame()
    {
        Debug.Log("Game Started!");

        StartCoroutine(SpawnZombies());
    }

    /// <summary>
    /// Repeatedly spawns zombies at randomly selected dirt mound positions.
    /// </summary>
    IEnumerator SpawnZombies()
    {
        while (true)
        {
            // Wait before spawning the next zombie.
            yield return new WaitForSeconds(zombieSpawnInterval);

            // Select a random dirt mound.
            int randomIndex = Random.Range(0, dirtMounds.Count);

            Transform selectedMound = dirtMounds[randomIndex];

            // Spawn zombie at the selected mound.
            Instantiate(arZombiePrefab, selectedMound.position, selectedMound.rotation);

            Debug.Log("Zombie Spawned!");
        }
    }
}
