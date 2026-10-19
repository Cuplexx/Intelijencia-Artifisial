using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class AB_Idle : StateMachineBehaviour
{
    private AnimalNPC npc;
    private float timer;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Como esto no es MonoBeheaviour NO puede hacer GetComponent. Se tiene que hacer atraves del animator.
        npc = animator.GetComponent<AnimalNPC>();
        //Iniciar el timer con un tiempo aleatorio
        timer = Random.Range(npc.idleTimeRange.x, npc.idleTimeRange.y);
    }

    //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            //Cambiar a otro estado Patrol usando la propia transicion del Animator
            animator.SetBool("IsPatroling", true);
        }

        //Si detecta un objeto peligroso en algun moment, pasa al estado Run Away
        if(npc.DetectDanger() != null)
        {
            animator.SetBool("IsRunningAway", true);
        }

    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("isIdle", false);
    }
}
