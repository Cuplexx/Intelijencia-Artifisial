using Unity.AI.Navigation.Samples;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class AB_Patrol : StateMachineBehaviour
{
    private AnimalNPC npc;
    private Vector3 destination;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc = animator.GetComponent<AnimalNPC>();
        //Mueve al agente a una posicion aleatoria
        destination = npc.GetRandomPosition();
        npc.agent.SetDestination(destination);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Calcular direccion al destino
        Vector3 direction = destination - animator.transform.position;
        //Quitar la altura de la dirección
        direction.y = 0;
        //Comprobar si se ha llegado al destino
        if(direction.sqrMagnitude <= npc.agent.stoppingDistance + 0.2f)
        {
            ChooseAction(animator);
        }

        //Si detecta un objeto peligroso en algun moment, pasa al estado Run Away
        if (npc.DetectDanger())
        {
            animator.SetBool("IsRunningAway", true);
        }
    }

    void ChooseAction(Animator animator)
    {
        int choice = Random.Range(1, 11);
        if(choice <= 7)
        {
            Debug.Log("MECAGO");
            //Pasar al estado de Evacuate
            animator.SetBool("IsPooing", true);
        }
        else
        {
            Debug.Log("Estoy Idle");
            //Pasar al estado de Idle
            animator.SetBool("isIdle", true);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Cuando salga de este estado por la razon que sea, cambia el bool de IsPatrolling a false
        animator.SetBool("IsPatroling", false);
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
