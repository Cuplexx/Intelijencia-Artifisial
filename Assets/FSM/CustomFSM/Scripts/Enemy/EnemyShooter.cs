using System.Collections;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState patrol;
    [SerializeField] private CombatState combat;
    [SerializeField] private AlertState alert;
    [SerializeField] private FindCoversState findCover;

    private StateMachine stateMachine;

    void Start()
    {
        //Crear y guardar una máquina de essstados.
        stateMachine = new StateMachine();
        //Empezar en un estado
        stateMachine.ChangeState(findCover);
        //Configurar las transiciones entre estados
        //Patrol -> Alert
        stateMachine.AddTransition(patrol, alert, TransitionType.PlayerDetected);
        //Alert -> Combat
        stateMachine.AddTransition(alert, combat, TransitionType.PlayerDetected);
        //Alert -> Patrol
        stateMachine.AddTransition(alert, patrol, TransitionType.PlayerDetected);
    }

    void Update()
    {
        //Se llama a la funcion Update de la máquina de estados.
        stateMachine.Update();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.indianRed;
        Gizmos.DrawWireSphere(transform.position, combat.attackRange);
        Gizmos.color = Color.navajoWhite;
        Gizmos.DrawWireSphere(transform.position, patrol.detectionRange);
        Gizmos.color = Color.aliceBlue;
        Gizmos.DrawWireSphere(transform.position, alert.hearingRange);
        Gizmos.color = Color.cornflowerBlue;
        Gizmos.DrawWireSphere(transform.position, findCover.searchRange);
    }
}
