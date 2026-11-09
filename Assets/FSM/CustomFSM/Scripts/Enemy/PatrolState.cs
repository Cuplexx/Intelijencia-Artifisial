using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class PatrolState : State
{
    [Header("MOVEMENT")]
    public NavMeshAgent agent;
    public Vector2 idleTimeInterval = new Vector2(2, 3);
    public Transform[] wayPoints;

    [Header("DETECTION")]
    //Indice del punto de ruta actual
    private int wayPointsIndex;
    public LayerMask detectionLayer;
    public float detectionRange;
    private float idleTimer;

    public override void OnEnter()
    {
        //Iniciar el recorrido desde el primer waypoint
        wayPointsIndex = 0;

        idleTimer = Random.Range(idleTimeInterval.x, idleTimeInterval.y);
        agent.SetDestination(wayPoints[wayPointsIndex].position);
    }
    public override void OnUpdate()
    {
        Vector3 direction = wayPoints[wayPointsIndex].position - agent.transform.position;
        direction.y = 0;
        
        if (direction.sqrMagnitude <= agent.stoppingDistance + 0.1f)
        {
            //Timer para estar quieto
            idleTimer -= Time.deltaTime;
            //Cuando acaba el timer pasa al siguiente waypoint
            if (idleTimer <= 0)
            {
                //Reiniciar el timer y pasar al siguiente punto.
                idleTimer = Random.Range(idleTimeInterval.x, idleTimeInterval.y);
                wayPointsIndex++;
                //Si ha llegado al último punto, vuleve a empezar desde el primero.
                if (wayPointsIndex >= wayPoints.Length)
                {
                    wayPointsIndex = 0;
                }
                agent.SetDestination(wayPoints[wayPointsIndex].position);
            }
        }
        //Detectar objetivos continuamente
        DetectTargets();
    }

    void DetectTargets()
    {
        Collider[] targets = Physics.OverlapSphere(agent.transform.position, detectionRange, detectionLayer);
        if (targets.Length > 0)
        {
            sm.ChangeState(stateToChange);
        }
    }
}
