using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ZombieSpawner : MonoBehaviour
{
    public static ZombieSpawner Instance;

    int wave;

    public GameObject zombiePrefab;
    public GameObject zombiePrefab2;

    public List<Transform> zombieSpawnPoints;

    public TextMeshProUGUI waveText;
    public TextMeshProUGUI highestWaveText;

    private void Awake() //Happens before the first frame
    {
        Instance = this;
        wave = 1;
        highestWaveText.SetText("Best: " + PlayerPrefs.GetInt("HighestWave"));
    }

    public void SpawnWaveOfZombies()
    {
        //print("Spawn Zombies");

        wave++;
        if (wave > PlayerPrefs.GetInt("HighestWave"))
        {
            //Yay high score!
            PlayerPrefs.SetInt("HighestWave", wave);
            highestWaveText.SetText("Best: " + PlayerPrefs.GetInt("HighestWave"));
        }
        waveText.SetText("Wave: " + wave);
        GameObject chosenPrefab = (Random.value > 0.5f) ? zombiePrefab : zombiePrefab2;

        for (int i = 0; i < wave; i++)
        {
            int rand = Random.Range(0, zombieSpawnPoints.Count);
            Instantiate(chosenPrefab, zombieSpawnPoints[rand].position, transform.rotation, transform);
        }

        
    }

    public void CountCurrentZombies()
    {
        Zombie[] allZombiesInScene = FindObjectsByType<Zombie>(FindObjectsSortMode.None);

        if (allZombiesInScene.Length == 1)
        {
            SpawnWaveOfZombies();
        }
    }

}
