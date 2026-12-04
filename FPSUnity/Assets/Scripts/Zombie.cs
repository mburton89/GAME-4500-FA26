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

        target = FindObjectOfType<Cannon>().transform;

        agent = GetComponent<NavMeshAgent>();

        agent.speed = moveSpeed;

        healthBarCanvas.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isARZombie)
        {
            SimpleChasePlayer();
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

    /// <summary>
    /// Moves the zombie toward the player using Transform instead of NavMesh.
    /// Used for AR gameplay where NavMesh isn't available.
    /// </summary>
    void SimpleChasePlayer()
    {
        // Calculate direction toward player
        Vector3 direction = target.position - transform.position;

        // Ignore vertical direction
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // Move toward player while preserving Y position
        Vector3 targetPosition = new Vector3(
            target.position.x,
            transform.position.y,
            target.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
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
            if (!isARZombie)
            { 
                ZombieSpawner.Instance.CountCurrentZombies();
            }
            Destroy(gameObject);
        }
    }
}
