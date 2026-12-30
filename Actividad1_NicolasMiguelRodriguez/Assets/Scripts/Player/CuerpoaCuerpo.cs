using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;

public class CuerpoaCuerpo : MonoBehaviour
{
    [SerializeField] private Transform hitController;
    [SerializeField] private float hitRatio;
    [SerializeField] private int hitDamage;

    protected EnemyController enemy;
    void Start()
    {
        enemy  = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HitMelee() 
    {

        Collider2D[] objects = Physics2D.OverlapCircleAll(hitController.position, hitRatio);

        foreach (Collider2D collider in objects)
        {
            if (collider.CompareTag("Enemy"))
            {
                collider.transform.GetComponent<EnemyController>().eTakeDamage(hitDamage);
            }
        }
    
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitController.position, hitRatio);
    }
}
