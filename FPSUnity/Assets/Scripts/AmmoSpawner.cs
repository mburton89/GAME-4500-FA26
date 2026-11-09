using UnityEngine;
using System.Collections;

public class AmmoSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static AmmoSpawner Instance;
    public bool canSpawnNow = true;
    public float delay = 10f;
    public GameObject ammoPrefab;
    public Transform ammoSpawnPoint;
    public Cannon cannonScript;
    public AmmoReload ammoReloadScript;



    private void Awake()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpawnNow == true)
        {
            Instance = this;
            SpawnAmmo();
        }

        //if (ammoReloadScript.pickedUpAmmo == true)
        //{
        //    cannonScript.ammo = cannonScript.ammo + 10;
        //    cannonScript.ammoText.SetText("Ammo: " + cannonScript.ammo);
        //}
    }

    public void DelaySpawnAmmo()
    {
        print("Waiting For Ammo");
        cannonScript.HandleAmmoPickup();
        StartCoroutine(WaitForRespawn());
    }

    private void SpawnAmmo()
    {
        GameObject newAmmoPickup = Instantiate(ammoPrefab, ammoSpawnPoint.position, transform.rotation, transform);
        newAmmoPickup.GetComponent<AmmoReload>().ammoSpawner = this;
        canSpawnNow = false;

        
    }

    private IEnumerator WaitForRespawn()
    {
        yield return new WaitForSeconds(delay);
        canSpawnNow = true;

    }
}
