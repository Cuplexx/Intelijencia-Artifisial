using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class RecoveringState : State
{
    public Vector2Int recoverTimeInterval = new Vector2Int(2, 5);
    public Transform transform;
    public float recoverySpeed = 200f;
    public GameObject afterRecoverPrefab;
    public EnemyShoot shoot;
    
    private float recoveryEndTime;

    public override void OnEnter()
    {   
        //Inicializar el timer con un tiempo aleatorio
        recoveryEndTime = Time.time + Random.Range(recoverTimeInterval.x, recoverTimeInterval.y);
    }

    public override TransitionType OnUpdate()
    {   
        if(Time.time >= recoveryEndTime)
        {   
            //Crear un objeto de recuperación terminada
            GameObject.Instantiate(afterRecoverPrefab, transform.position - Vector3.up, transform.rotation);
            //Terminar con una transicion de TIEMPO FINALIZADO
            return TransitionType.Timeout;
        }

        //Dar vueltas como un molinillo
        transform.Rotate(0, recoverySpeed * Time.deltaTime, 0);

        return TransitionType.None;
    }

    public override void OnExit()
    {
        shoot.Reload();
    }
}
