using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
[System.Serializable]
public class FindCoversState : State
{
    public float searchRange = 12;
    public LayerMask coverLayers;
    public float speedModifier = 3;

    public NavMeshAgent agent;

    public override void OnEnter()
    {
        FindCover();
    }

    public override TransitionType OnUpdate()
    {
        return TransitionType.None;
    }

    void FindCover()
    {
        Collider[] covers = Physics.OverlapSphere(agent.transform.position, searchRange, coverLayers);
        if (covers.Length <= 0) return;

        //Buscar la posicion dentro de la NavMesh más cercana a la posición de la cobertura
        if (NavMesh.SamplePosition(covers[0].transform.position, out NavMeshHit hit, agent.height * 2, agent.areaMask))
        {
            //Guardar la posicion de la cobertura ya dentro del NavMesh
            Vector3 coverPos = hit.position;
            //Buscar la arista de la NavMesh más cercana a la posición de la cobertura
            //La arista guarda la normal de la superficie que es lo que nos interesa
            if (NavMesh.FindClosestEdge(covers[0].transform.position, out hit, agent.areaMask))
            {
                agent.SetDestination(hit.position);
            }
        }
    }
}
