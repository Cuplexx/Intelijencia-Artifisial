using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState patrol;
    [SerializeField] private CombatState combat;
    private StateMachine stateMachine;

    void Start()
    {
        //Crear y guardar una máquina de essstados.
        stateMachine = new StateMachine();
        //Empezar en un estado
        stateMachine.ChangeState(patrol);
    }

    void Update()
    {
        //Se llama a la funcion Update de la máquina de estados.
        stateMachine.Update();
    }
}
