using System;
using UnityEngine;

public class LivingEntity : MonoBehaviour, IDamageable
{
    public float startinghealth = 100f;
    public float health { get; protected set; }

    public bool dead;
    public event Action onDeath;

    protected virtual void OnEnable()
    {
        dead = false;
        health = startinghealth;
    }

    public virtual void OnDamage(float damage, Vector3 hitpoint, Vector3 hitNormal)
    {
        health -= damage;

        if (health <= 0 && !dead)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if(onDeath != null)
        {
            onDeath();
        }

        dead = true;
    }
}
