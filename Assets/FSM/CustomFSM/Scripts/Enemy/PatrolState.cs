using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class PatrolState : State
{
    public NavMeshAgent agent;
    public Vector2 idleTimeInterval = new Vector2(2, 3);
    public Transform[] wayPoints;

    //Indice del punto de ruta actual
    private int wayPointsIndex;

    public override void OnEnter()
    {
        //Iniciar el recorrido desde el primer waypoint
        wayPointsIndex = 0;
        agent.SetDestination(wayPoints[wayPointsIndex].position);
    }
    public override void OnUpdate()
    {
        Vector3 direction = wayPoints[wayPointsIndex].position - agent.transform.position;
        if(direction.sqrMagnitude <= agent.stoppingDistance)
        {
            wayPointsIndex ++;
            //Si ha llegado al último punto, vuleve a empezar desde el primero.
            if(wayPointsIndex >= wayPoints.Length)
            {
                wayPointsIndex = 0;
            }
            agent.SetDestination(wayPoints[wayPointsIndex].position);
        }
    }



}
