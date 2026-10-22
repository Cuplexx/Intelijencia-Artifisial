using System.Dynamic;
using Unity.VisualScripting;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.AI;

public class AnimalNPC : MonoBehaviour
{
    //Tiempo que dura el Idle (aleatorio)
    public Vector2 idleTimeRange = new Vector2(3, 5);
    public NavMeshAgent agent;
    //Cómo de lejos puede moverse
    public float moveDistance = 6f;
    //Cuanto tiempo se queda cagando (aleatorio)
    public Vector2 poopTimeRange = new Vector2(6, 8);
    //Rango para detectar cosas peligrosas
    public float detectionRange = 4f;
    //Capas que considera como objetos peligrosos
    public LayerMask dangerLayers;
    //Distancia a la uqe huye cuando escapa de un peligro
    public float runAwayDistance = 6;
    //Ángulo con el que modificará la dirección de huida (aleatoriamente)
    [Range(0,110)]
    public float runAwayAngle = 90;


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    //Calcula una posicion aleatoria dentro del NavMesh
    public Vector3 GetRandomPosition()
    {   
        //Generar una posicion aleatoria en base a la distancia de movimiento
        Vector3 position = new Vector3(Random.Range(-moveDistance, moveDistance), 0, Random.Range(-moveDistance, moveDistance));
        //Hay que sumarle la posicion del objeto o si no será siempre respecto al origen del mundo (0,0,0)
        position += transform.position;

        //Con esta funcion se puede comprobar si el puto esta dentro de la NavMesh
        //El valor de maxDistance siempre es el doble de la altura de la agente
        if(NavMesh.SamplePosition(position, out NavMeshHit hit, agent.height * 2, NavMesh.AllAreas))
        {
            //Devuelve una posicion valida dentro del NavMesh
            return hit.position;
        }

        return Vector3.zero;
    }

    //Funcion para detectar objetos peligrosos a su alrededor
    public Transform DetectDanger()
    {
        //Guardar todos los colliders detectados por el Overlap
       Collider[] detectedObjetcs = Physics.OverlapSphere(transform.position, detectionRange, dangerLayers);
        if(detectedObjetcs.Length > 0)
        {
            //Devuelve el primer objeto que haya detectado sea el que sea.
            return detectedObjetcs[0].transform;
        }
        //Si no detecta nada devuelve null
        return null;
    }

    private void OnDrawGizmos()
    {
        //Rango de movimiento
        Gizmos.color = Color.cornflowerBlue;
        Gizmos.DrawWireSphere(transform.position, moveDistance);
        //Rango de deteccion de objetos peligrosos
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
