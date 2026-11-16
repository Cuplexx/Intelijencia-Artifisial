using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class AlertState : State
{
    //Rango del OverlapSphere
    public float hearingRange = 6;
    //Ángulo del cono de visión
    public float vissionAngle = 90;
    public LayerMask detectionLayers;
    public NavMeshAgent agent;
    private Transform player;

    public override void OnEnter()
    {
        //Va a la última posicion en la que vió al jugador (la posición en la que esté en ese momento)
        player = GameObject.FindWithTag("Player").transform;
        agent.SetDestination(player.position);        
    }
    public override TransitionType OnUpdate()
    {
        Collider[] targets = Physics.OverlapSphere(agent.transform.position, hearingRange);
        if (targets.Length > 0)
        {
            //Calcula la direccion hacia el objetivo detectado (player)
            Vector3 dirToTarget = player.position - agent.transform.position;
            dirToTarget.y = 0;
            //Calcular el producto escalar eentre la direccion a la que mira y donde está el objetivo
            float dotProduct = Vector3.Dot(agent.transform.forward, dirToTarget.normalized);
            //Comprobar si está en su rango de vision
            if (dotProduct >= Mathf.Cos(vissionAngle * .5f * Mathf.Deg2Rad))
            {

                return TransitionType.PlayerDetected;
            }
        }

        //Si llega a la posicion donde vio al objetivo pero no lo detecta
        if (agent.remainingDistance < agent.stoppingDistance + 0.1f)
        {
            return TransitionType.PlayerDetected;
        }

        return TransitionType.None;
    }
}
