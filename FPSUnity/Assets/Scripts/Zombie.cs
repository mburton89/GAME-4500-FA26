using System;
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

    public bool isArZombie;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;

        target = FindObjectOfType<Cannon>().transform;

        if(!isArZombie)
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
        if (isArZombie)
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
        //calc direction toward player
        Vector3 direction = target.position - transform.position;

        //rotate toward target
        transform.rotation = Quaternion.LookRotation(direction);

        //find position
        Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, target.position.z);

        //move toward; ignore y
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

            if(!isArZombie)
            {
                ZombieSpawner.Instance.CountCurrentZombies();
            }
            
            Destroy(gameObject);
        }
    }
}
