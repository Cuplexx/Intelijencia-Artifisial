using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState patrol;
    [SerializeField] private CombatState combat;
    [SerializeField] private AlertState alert;
    private StateMachine stateMachine;

    void Start()
    {
        //Crear y guardar una máquina de essstados.
        stateMachine = new StateMachine();
        //Empezar en un estado
        stateMachine.ChangeState(patrol);
        //Asignar los estados a cambiar cuando se cumplan condiciones
        alert.Setup(stateMachine, alert);
        patrol.Setup(stateMachine,combat);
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
    }
}
