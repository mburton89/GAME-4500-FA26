using UnityEngine;
using TMPro;

public class AmmoReload : MonoBehaviour
{

    public Cannon cannonScript;
    //public TextMeshProUGUI ammoText;
    public AmmoSpawner ammoSpawner;
    public AmmoSpawner delay;
    public bool pickedUpAmmo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<FPSController>())
        {
            //cannonScript.ammo = cannonScript.ammo + 10;
            //cannonScript.ammoText.SetText("Ammo: " + cannonScript.ammo);

            pickedUpAmmo = true;
            print("Picked Up Ammo");

            ammoSpawner.canSpawnNow = false;
            ammoSpawner.DelaySpawnAmmo();
            Destroy (gameObject);

            //pickedUpAmmo=false;
        }
    }

}


