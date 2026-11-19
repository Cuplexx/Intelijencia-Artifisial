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

    //El producto escalar minimo que considerará una cobertura valida
    public float minimumDotProduct = -.5f;
    //Cuando busca cobertura en el lado contrario del objeto cuando desplaza la posicion original en esa direccion.
    public float normalDisplacement = 2f;

    private Transform player;

    public override void OnEnter()
    {
        if(player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }

        FindCover();
    }

    public override TransitionType OnUpdate()
    {
        //Si llega a la posicion donde se esconde
        if(agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            //Devuelve una transicion de tipo ESCONDIDO
            return TransitionType.BehindCover;
        }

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

            //Calcular la direccion de la cobertura hacia el jugador
            Vector3 dirToTarget = (player.position - coverPos).normalized;

            //Buscar la arista de la NavMesh más cercana a la posición de la cobertura
            //La arista guarda la normal de la superficie que es lo que nos interesa
            if (NavMesh.FindClosestEdge(coverPos, out hit, agent.areaMask))
            {
                if(IsValidCover(dirToTarget, hit.normal) == true)
                {
                    agent.SetDestination(hit.position);
                }
                //Si no es ua cobertura valida hay que buscar una posicion en el borde contrario.
                else
                {
                    FindOpositeEdge(coverPos, hit.normal);
                }
            }
        }
    }

    //Busca una cobertura en el que el borde contrario al que se haya encontrado primero
    void FindOpositeEdge(Vector3 coverPos, Vector3 normalDir)
    {

        //Desplazar la posición de la cobertura hacia el lado contrario para encontrar ese borde
        coverPos -= normalDir * normalDisplacement;

        if(NavMesh.SamplePosition(coverPos, out NavMeshHit hit, agent.height * 2, agent.areaMask))
        {
            //Guardar la posicion de la cobertura ya dentro del NavMesh
            coverPos = hit.position;

            //Calcular la direccion de la cobertura hacia el jugador
            Vector3 dirToTarget = (player.position - coverPos).normalized;

            //Buscar la arista de la NavMesh más cercana a la posición de la cobertura
            //La arista guarda la normal de la superficie que es lo que nos interesa
            if (NavMesh.FindClosestEdge(coverPos, out hit, agent.areaMask))
            {
                if (IsValidCover(dirToTarget, hit.normal) == true)
                {
                    agent.SetDestination(hit.position);
                }
            }
        }
    }

    private bool IsValidCover(Vector3 dirToTarget, Vector3 coverNormal)
    {
        //Calcular el producto escalar entre la direccion de la cobertura al jugador y la normal de la cobertura
        float dotProduct = Vector3.Dot(dirToTarget, coverNormal);
        //Si ambas direcciones son contrarias la cobertura es valida
        return dotProduct <= minimumDotProduct;
    }


}
