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
        //Step 1: Send Ray Forward From Camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        //Step 2: Get Data From Raycast + Check Collision
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            //Step 3: Spawn Dirt Mound In "Hit" Location
            GameObject newDirtMound = Instantiate(dirtMoundPrefab, hit.point, Quaternion.identity, hit.transform);

            //Step 4: Add New Dirt Mound To ARGameManager List
            ARGameManager.instance.activeDirtMounds.Add(newDirtMound.transform);
            ARGameManager.instance.numberOfDirtMoundsToSpawn--;

            //Step 5: Start Game If No More Mounds To Spawn
            if (ARGameManager.instance.numberOfDirtMoundsToSpawn <= 0)
            {
                ARGameManager.instance.StartGame();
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
