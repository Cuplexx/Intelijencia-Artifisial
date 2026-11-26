
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class CombatState : State
{
    public NavMeshAgent agent;
    public Transform target;
    public float attackRange = 6;
    public float timeToAttack = 0.5f;
    public float rotationSpeed = 5;
    private float attackTimer;
    public EnemyShoot shoot;


    public override void OnEnter()
    {
        //Si es la primera vez que entra al estado busca al jugador por tag
        if(target == null)
        {
            target = GameObject.FindWithTag("Player").transform;
        }

        //cambiar la stoppingDistance por el rango de ataque para que pare cuando ataca
        agent.stoppingDistance += attackRange;
    }

    public override TransitionType OnUpdate()
    {
        agent.SetDestination(target.position);
        Vector3 targetDir = target.position - agent.transform.position;
        targetDir.y = 0;
        if(targetDir.sqrMagnitude <= attackRange * attackRange)
        {
            Shoot();
        }
        //Mirar hacia el objetivo
        LookAtPlayer(targetDir);

        //Si se queda sin balas sale del estado con transicion SALIR DEL COMBATE
        if(shoot.currentAmmo <= 0)
        {
            return TransitionType.OutOfCombat;
        }

        return TransitionType.None;
    }

    public override void OnExit()
    {
        //Devolvemos la stoppingDistance a su valor original
        agent.stoppingDistance -= attackRange;
    }

    void Shoot()
    {
        if(Time.time >= attackTimer)
        {
            attackTimer = Time.time + timeToAttack;
            shoot.ShootAtTarget(target);
        }
    }

    void LookAtPlayer(Vector3 playerDir)
    {
        //Calcular la rotacion y rotar para mirar hacia el jugador
        Quaternion rotation = Quaternion.LookRotation(playerDir);
        agent.transform.rotation = Quaternion.Slerp(agent.transform.rotation, rotation, Time.deltaTime * rotationSpeed);
    }
    
}
