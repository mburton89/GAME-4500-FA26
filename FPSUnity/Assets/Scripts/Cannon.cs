using UnityEngine;
using TMPro;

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

         if (Input.GetMouseButtonDown(1))
        {
            PlaceDirtMound();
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

    void PlaceDirtMound()
    {
        // step 1: send ray forward from the camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        //step 2: get data from raycast and check if it hit something
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            //step 3: spawn a dirt mound in the hit location
            GameObject newDirtMound = Instantiate(dirtMoundPrefab, hit.point, Quaternion.identity);

            //step 4: Add the new dirt mound to the ARGamemanager List of mounds
            ARManager.instance.activeDirtMounds.Add(newDirtMound.transform);
            ARManager.instance.numberOfDirtMoundsToSpawn--;
            //step 5 Start Game if no more dirt mounds to spawn
            if (ARManager.instance.numberOfDirtMoundsToSpawn <= 0)
            {
                ARManager.instance.StartGame();
            }

        }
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
