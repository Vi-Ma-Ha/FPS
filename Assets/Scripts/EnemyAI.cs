using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{

    [SerializeField] Transform target;

    [SerializeField] float chaseRange = 5.0f;

    [SerializeField] float turnSpeed = 5.0f;

    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private AudioSource _audioSource;

    float distanceToTarget = Mathf.Infinity;

    private bool isProvoked = false;

    NavMeshAgent nma;

    EnemyHealth health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nma = GetComponent<NavMeshAgent>();

         health = GetComponent<EnemyHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if(health.isDead)
        {
            _audioSource.clip = _audioClip;
            _audioSource.Play();
            
            enabled = false;

            nma.enabled = false;

            return;
        }

        distanceToTarget = Vector3.Distance(target.position, transform.position);

        if(isProvoked)
        {
            EngageTarget(); 
        }

        else if(distanceToTarget <= chaseRange)
        {
            isProvoked = true;
        }
    }

    private void EngageTarget()
    {
        FaceTarget();

        if(distanceToTarget >= nma.stoppingDistance)
        {
            ChaseTarget();
        }

        if(distanceToTarget <= nma.stoppingDistance)
        {
            AttackTarget();
        }
    }

    private void ChaseTarget()
    {
        GetComponent<Animator>().SetBool("attack", false);

        GetComponent<Animator>().SetTrigger("run");

        nma.SetDestination(target.position);
    }

    private void AttackTarget()
    {
        GetComponent<Animator>().SetBool("attack", true);
        //TEMP show enemy attacking
        // print(name + " is attacking " + target.name);
    }

    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;

        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));

        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    public void OnDamageTaken()
    {
        isProvoked = true;
    }

    void OnDrawGizmosSelected()
    {
        //display chase radius when selected
        Gizmos.color = Color.purple; //choose a color
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}
