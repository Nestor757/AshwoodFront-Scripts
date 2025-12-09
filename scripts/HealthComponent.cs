using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public event EventHandler<OnHealthChangedEventArgs> OnHealthChanged;
    public class OnHealthChangedEventArgs : EventArgs
    {
        public float HPNormalized;
        public string health;
        public string maxHealth;
    }

    [SerializeField] private float health;
    [SerializeField] private int maxHealth;
    [SerializeField] private GameObject effectDestroyed;
    [SerializeField] private DropOnDeath drop;

    private void Start()
    {
        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            HPNormalized = health / maxHealth,
            health = health.ToString(),
            maxHealth = maxHealth.ToString()
        }) ;
    }

    public void GetDamage(float damage)
    {
        health -= damage;
   
        if (health <= 0)
        {
            Destroy(gameObject);
            Instantiate(effectDestroyed, transform.position, Quaternion.identity);
            drop.Drop();
        }

        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            HPNormalized = health / maxHealth,
            health = health.ToString(),
            maxHealth = maxHealth.ToString()
        });
    }

    public void AddHP(int HPCount)
    {
        health += HPCount;

        if (health > maxHealth)
        {
            health = maxHealth;
        }

        OnHealthChanged?.Invoke(this, new OnHealthChangedEventArgs
        {
            HPNormalized = health / maxHealth,
            health = health.ToString(),
            maxHealth = maxHealth.ToString()
        });
    }

    public float GetHealth()
    {
        return health;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}
