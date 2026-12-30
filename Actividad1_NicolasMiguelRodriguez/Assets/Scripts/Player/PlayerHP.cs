using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    //Puntos de Vida del personaje
    private int maxHP;
    public int currentHP;

    private float invulnTimer;

    [SerializeField]private Slider HPSlider;

    [SerializeField] private DeathFade deathFade;
    
    private bool dead;

    private void Start()
    {
        maxHP = 5;
        currentHP = maxHP;

        HPSlider.minValue = 0;
        HPSlider.maxValue = maxHP;
        HPSlider.value = currentHP;
    }

    private void Update()
    {
        if (invulnTimer >0f)
        {
            invulnTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        FallTrigger fall = collision.GetComponent<FallTrigger>();
        if (fall)
        {
            fall.damage = 1;
            TakeDamage(fall.damage);
            
        }
    }

    public void TakeDamage(int damage)
    {
        if (invulnTimer > 0f)
        {
            return;
        }
        invulnTimer = 0.7f;
        currentHP -= damage;
        HPSlider.value = currentHP;

        if (currentHP <= 0 && !dead)
        {
            deathFade.Play();
            Destroy(gameObject);

            dead = true;
            
        }
    }

}
