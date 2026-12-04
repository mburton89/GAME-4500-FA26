using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Zombie : MonoBehaviour
{
    public float moveSpeed;

    public float maxHealth;
    float currentHealth;

    Transform target;
    NavMeshAgent agent;

    public GameObject zombieGuts;

    public AudioSource takeDamageSound;

    public Image healthBarFill;

    public GameObject healthBarCanvas;

    public bool isARZombie;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;

        target = FindObjectOfType<FPSController>().transform;

        if (!isARZombie)
        {

            agent = GetComponent<NavMeshAgent>();

        }

        agent = GetComponent<NavMeshAgent>();

        agent.speed = moveSpeed;

        healthBarCanvas.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       
        if (isARZombie)
        {
            ChasePlayerViaTransform();

        }
        else
        {

            ChasePlayerViaNavMesh();


        }
    }

    void ChasePlayerViaNavMesh()
    {
        agent.destination = target.position;
    }

    void ChasePlayerViaTransform()
    {
        //Step 1: Calculate directions toward player
        Vector3 direction = target.position - transform.position;
      
        //Step 2
        transform.rotation = Quaternion.LookRotation(direction);

        //Step 3

        Vector3 targetPosition = new Vector3(target.position.x, transform.position.z);

        //Step 4
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);



    }



    public void TakeDamage(float damageToTake)
    { 
        currentHealth -= damageToTake;
        takeDamageSound.Play();

        healthBarFill.fillAmount = currentHealth / maxHealth;

        healthBarCanvas.gameObject.SetActive(true); 

        if (currentHealth <= 0)
        {
            Instantiate(zombieGuts, transform.position, transform.rotation, null);
            ZombieSpawner.Instance.CountCurrentZombies();
            Destroy(gameObject);



            if (!isARZombie)
            {

                ZombieSpawner.Instance.CountCurrentZombies();


            }

            Destroy(gameObject);


        }
    }
}
