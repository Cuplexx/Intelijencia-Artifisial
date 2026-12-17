using System.Xml;
using UnityEngine;

public class PlayerHitBox : MonoBehaviour
{
    private SimplePlayer simplePlayer;

    void Start()
    {
        simplePlayer = GetComponentInParent<SimplePlayer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        //si detecta a un ComplexEnemy intenta hacerte daño
        if(other.TryGetComponent(out ComplexEnemy enemy))
        {
            //Si el enemigo esta bloqueadno comprueba si le ataca por la espalda o no
            if(enemy.state == EnemyState.Blocking)
            {
                Vector3 dirFromEnemy = transform.position - enemy.transform.position;
                if(Vector3.Dot(dirFromEnemy.normalized, enemy.transform.forward) > 0)
                {
                    simplePlayer.GetBlocked();
                }
            }
        }
    }

}
