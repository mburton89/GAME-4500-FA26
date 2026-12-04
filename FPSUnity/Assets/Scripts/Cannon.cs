using UnityEngine;
using TMPro;
using System;

public class Cannon : MonoBehaviour
{
    public float fireRate;
    public float shootVelocity;
    public GameObject projectilePrefab;
    public AudioSource shootSound;
    public Transform projectileSpawnPoint;

    public int startingAmmo;
    public int currentAmmo;
    public TextMeshProUGUI ammoText;

    public GameObject dirtMoundPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && currentAmmo > 0)
        {
            Shoot();
        }
        else if (Input.GetMouseButtonDown(1) && ARMiniGameManager.instance.dirtMoundsToSpawn > 0)
        {
            PlaceDirtMound();
        }
    }

    void PlaceDirtMound()
    {
        // Raycast forward from the camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        RaycastHit hit;

        // Check if ray hits something
        if (Physics.Raycast(ray, out hit, 100f))
        {
            // Spawn dirt mound at hit location
            GameObject newDirtMound = Instantiate(dirtMoundPrefab, hit.point, Quaternion.identity);

            ARMiniGameManager.instance.dirtMounds.Add(newDirtMound.transform);

            // Decrease remaining mounds
            ARMiniGameManager.instance.dirtMoundsToSpawn--;

            // Start game when all mounds are placed
            if (ARMiniGameManager.instance.dirtMoundsToSpawn <= 0)
            {
                ARMiniGameManager.instance.StartGame();
            }
        }
    }

    void Shoot()
    {
        //OUR SHOOT CODE
        print("Shoot");

        //Step 1: Instantiate/Spawn projectile prefab in projectile spawn point
        GameObject newProjectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, transform.rotation);

        //Step 2: Add forward force to it
        newProjectile.GetComponent<Rigidbody>().AddForce(projectileSpawnPoint.forward * shootVelocity);

        //Step 3: Make plunk SFX 
        shootSound.Play();

        //Step 4: Despawn projectile after X seconds
        Destroy(newProjectile, 5);

        currentAmmo--;

        UpdateAmmoUI();
    }

    public void UpdateAmmoUI()
    {
        string ammoString = "Ammo: " + currentAmmo;
        ammoText.SetText(ammoString);
    }

    public void HandleAmmoPickup(int numberOfAmmo)
    {
        currentAmmo += numberOfAmmo;
        UpdateAmmoUI();
    }
}
