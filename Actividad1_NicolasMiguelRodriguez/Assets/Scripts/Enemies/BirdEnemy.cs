using UnityEngine;

public class BirdEnemy : EnemyController
{
    private GameObject player;

    public bool chaseP;
    [SerializeField]private Transform startPoint;
    //Clase Hija que hereda de EnemyController
    protected virtual void Start()
    {
        eHP = 30;
        eMovementSpeed = 1.5f;
        eAttackDamage = 1;

        damage = eAttackDamage;

        player = GameObject.FindGameObjectWithTag("Player");


    }

    // Update is called once per frame
    protected void Update()
    {
        if (player == null)
        {
            return;
        }
        

        if (chaseP == true)
        {
            ChasePlayer();
        }
        else
        {
            StartPosition();
        }

        eFlip(); 
    }
    private void ChasePlayer() 
    {

        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, eMovementSpeed * Time.deltaTime);
    
    }

    private void StartPosition() 
    {

        transform.position = Vector2.MoveTowards(transform.position, startPoint.position, eMovementSpeed * Time.deltaTime);
    
    }

    private void eFlip() 
    {
        if (transform.position.x > player.transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }


    }
}
