using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions.Must;
using UnityEngine.VFX;

public enum EnemyState
{
    Combat, Attacking, Blocking
}

public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    public EnemyState state;
    //Distancia en la cual empieza a estar en rango de "combate" y moverse alrededor poco a poco
    [SerializeField] private float combatRange = 3;
    //Posibles valores de rotacion para calcular la posición alrededor del objetivo
    [SerializeField] private int[] rotationAroundValues = new int[] { -5, 5, -10, 10, -15, 15 };
    [SerializeField] private float lookAtTargetSpeed = 4;
    //Tiempo que espera antes de moverse alrededor del objetivo
    [SerializeField] private Vector2 moveAroundTimeInterval = new Vector2(1.5f, 2);
    //Velociada del agente cuando se impulse para atacar
    [SerializeField] private float attackImpulseSpeed = 10;
    //Velocidad del agente por defecto cuando está en combate
    [SerializeField] private float combatMovementSpeed = 1.5f;

    [SerializeField] private float attackStopDistance = 1.5f;
    [SerializeField] private Vector2 attackTimeInterval = new Vector2(2, 3);

    //Probabilidad de bloquear un ataque cuando lo detecta
    [SerializeField] private float blockChance = .5f;

    private float timeToMoveAround;
    private float timeToAttack;

    private NavMeshAgent agent;

    private PlayerAtackDetector attackDetector;

    private Animator anim;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        attackDetector = GetComponent<PlayerAtackDetector>();
        //No queremos que el agente mire hacia donde se mueve mientras está en combate
        anim = GetComponent<Animator>();
        agent.updateRotation = false;
        agent.speed = combatMovementSpeed;
        timeToAttack = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }

   
    void Update()
    {
        switch (state)
        {
            case EnemyState.Combat:
                 MoveAroundTarget();
                 LookAtTarget();
                 TryToAttack();
                 DetectPlayerAttack();
                break;

            case EnemyState.Attacking:
                break;

            case EnemyState.Blocking:
                break;
        }
    }

    void LookAtTarget()
    {
        Vector3 dirToTarget = target.position - transform.position;
        dirToTarget.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToTarget.normalized), Time.deltaTime * lookAtTargetSpeed);
    }

    Vector3 CalculatePositionAround()
    {
        Vector3 dirFronTarget = transform.position - target.position;
        dirFronTarget.y = 0;
        //Calcular una rotación aleatoria dentro de los valores posibles
        int rotationAmount = rotationAroundValues[Random.Range(0, rotationAroundValues.Length)];
        //Rotar la direccion para calcular una nueva posicion aleatoria del objetivo
        dirFronTarget = Quaternion.Euler(0, rotationAmount, 0) * dirFronTarget;
        //Calcular la posición exacta alrededor del objetivo, más cerca o más lejos
        Vector3 positionAround = dirFronTarget.normalized * Random.Range(combatRange -1, combatRange);
        //Añadirle la posicion del objetivo para que sea respeco a él y no respecto a 0,0,0
        positionAround += target.position;
        return positionAround;
    }

    void MoveAroundTarget()
    {
        if(Time.time >= timeToMoveAround)
        {
            timeToMoveAround = Time.time + Random.Range(moveAroundTimeInterval.x, moveAroundTimeInterval.y);
            agent.SetDestination(CalculatePositionAround());
        }
    }

    void TryToAttack()
    {
        if(Time.time >= timeToAttack)
        {
            Attack();
        }
    }

    void Attack()
    {
        //Cambiar estado a ATACANDO
        state = EnemyState.Attacking;
        Vector3 dirToTarget = target.position - transform.position;
        dirToTarget.y = 0;
        Vector3 attackDestination = transform.position + dirToTarget.normalized * attackStopDistance;
        agent.speed = attackImpulseSpeed;
        agent.SetDestination(attackDestination);
        anim.SetTrigger("Attack");
    }

    void EndAttack()
    {
        //Cambiar estado a COMBATE
        state = EnemyState.Combat;
        agent.speed = combatMovementSpeed;
        timeToAttack = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }

    void DetectPlayerAttack()
    {
        //Comprueba si detecta algún ataque del jugador
        bool attackDetected = attackDetector.Detect();
        if(attackDetected == true)
        {
            TryBlockAttack();
        }
    }

    void TryBlockAttack()
    {
        if(Random.Range(0f, 1f) <= blockChance)
        {
            Debug.Log("Te parreo tonoto JEJEJEJE >:D");
            //Cambiamos el estado a BLOQUEANDO
            state = EnemyState.Blocking;
            //Activar la animación de bloqueo
            anim.SetTrigger("Block");
        }
    }

    public void EndBlocking()
    {
        //Cambiamos el estado a COMBATE
        state = EnemyState.Combat;
        Attack();
    }

    private void OnDrawGizmos()
    {
        if(target != null)
        {
            Gizmos.color = Color.floralWhite;
            Gizmos.DrawWireSphere(target.position, combatRange);
            Gizmos.color = Color.mediumSlateBlue;
            Gizmos.DrawWireSphere(target.position, attackImpulseSpeed);
        }
    }
}
