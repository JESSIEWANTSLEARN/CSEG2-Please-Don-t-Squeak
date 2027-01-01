using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStat : MonoBehaviour
{
    [SerializeField] private float MaxHealth = 100f;
    [SerializeField] private float MaxStamina = 100f;

    [SerializeField] private float Health = 100f;
    [SerializeField] private float Stamina = 100f;

    [SerializeField] private float healthRegen = 16f;
    [SerializeField] private float staminaRegen = 16f;
    [SerializeField] private float staminaDrain = 20f;

    [SerializeField] private int Key = 0;



    public float GetHealth()
    {
        return Health;
    }
    public void SetHealth(float Health)
    {
        this.Health = Health;
    }


    public float GetStamina()
    {
        return Stamina;
    }

    public void SetStamina(float Stamina)
    {
        this.Stamina = Stamina;
    }


    public int GetKey()
    {
        return Key;
    }



    public void HealthRegen()
    {
        if (Health < MaxHealth)
        {
            Health = Health + healthRegen * Time.fixedDeltaTime;
            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
    }


    public void StaminaRegen()
    {
        if (Stamina < MaxStamina)
        {
            Stamina = Stamina + staminaRegen * Time.fixedDeltaTime;
            if (Stamina > MaxStamina)
            {
                Stamina = MaxStamina;
            }
        }
    }



    public void HealthDrain(float damage)
    {
        Health = Health - damage;
        if (Health <= 0f)
        {
            Health = 0f;
            SceneManager.LoadScene("DefeatScene");
        }
    }


    public void StaminaDrain()
    {
        Stamina = Stamina - staminaDrain * Time.deltaTime;
        if (Stamina <= 0f)
        {
            Stamina = 0f;
        }
    }



    void FixedUpdate()
    {
        HealthRegen();
        StaminaRegen();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.name);

        if (collision.CompareTag("Key"))
        {
            Key++;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Exit") && Key == 3)
        {
            SceneManager.LoadScene("VictoryScene");
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        if (collision.gameObject.CompareTag("Enemy"))
        {
            HealthDrain(25f);
        }
    }
}
