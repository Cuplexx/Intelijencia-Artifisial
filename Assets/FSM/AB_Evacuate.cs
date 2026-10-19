using Unity.VisualScripting;
using UnityEngine;

public class AB_Evacuate : StateMachineBehaviour
{
    private AnimalNPC npc;
    private float timer;
    private float poopingSpeed = 8000;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Como esto no es MonoBeheaviour NO puede hacer GetComponent. Se tiene que hacer atraves del animator.
        npc = animator.GetComponent<AnimalNPC>();
        //Iniciar el timer con un tiempo aleatorio
        timer = Random.Range(npc.poopTimeRange.x, npc.poopTimeRange.y);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            //Cambiar a otro estado Patrol usando la propia transicion del Animator
            animator.SetBool("isIdle", true);
        }

        animator.transform.Rotate(0, poopingSpeed * Time.deltaTime, 0);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsPooing", false);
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
