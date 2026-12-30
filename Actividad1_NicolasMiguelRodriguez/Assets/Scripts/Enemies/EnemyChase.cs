using UnityEngine;

public class EnemyChase : MonoBehaviour
{

    [SerializeField] private BirdEnemy[] enemyArray;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        foreach(BirdEnemy enemy in enemyArray) 
        {
            enemy.chaseP = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        foreach (BirdEnemy enemy in enemyArray)
        {
            enemy.chaseP = false;
        }
    }
}
