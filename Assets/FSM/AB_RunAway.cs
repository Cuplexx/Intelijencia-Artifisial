using Unity.VisualScripting;
using UnityEngine;

public class AB_RunAway : StateMachineBehaviour
{
    private AnimalNPC npc;

    private Vector3 destination;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc = animator.GetComponent<AnimalNPC>();
        //Cuando intenta huir hay una probabilidad de que se ponga nerviosos y se vaya a cagar
        if(Random.Range(1, 11) <= 2)
        {
            animator.SetBool("IsPooing", true);
            return;
        }
        //Huir en cuanto entra en este estado
        destination = GetRunawayPosition(animator);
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
        if (direction.sqrMagnitude <= npc.agent.stoppingDistance + 0.2f)
        {
            if(npc.DetectDanger() == null)
            {
                animator.SetBool("isIdle", true);
            }
            else
            {
                destination = GetRunawayPosition(animator);
                npc.agent.SetDestination(destination);
            }
        }
}
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsRunningAway", false);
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

    private Vector3 GetRunawayPosition(Animator anim)
    {
        //Si por lo que sea el objeto peligroso es NULL, huye en una dirección aleatoria
        if(npc.DetectDanger() == null)
        {
            return npc.GetRandomPosition();
        }

        //Calcular la direccion en la que se encuentra el objeto peligroso
        Vector3 direction = anim.transform.position - npc.DetectDanger().position;
        //Calcular rotacion aleatoria
        int randomrotation = Random.Range(0, Mathf.RoundToInt(npc.runAwayAngle * 0.5f));
        //Aplicar una rotacion a la direccion de huida
        direction = Quaternion.Euler(0, randomrotation, 0) * direction.normalized;
        //Calcular y devolver la posicion sumando la nueva direccion a la posicion actual
        return anim.transform.position + direction.normalized * npc.runAwayDistance;
    }
}
