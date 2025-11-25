using UnityEngine;


public class Character : Identity
{
    [Header("Character Stats")]
    public int maxHealth = 10;
    public int currentHealth = 10;


    protected bool canBreakWalls = false;


    public virtual void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"{name} healed for {amount}. Current HP: {currentHealth}");
    }


    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        Debug.Log($"{name} took {damage} damage. Remaining HP: {currentHealth}");
    }


    protected virtual void Die()
    {
        Debug.Log($"{name} has died.");
    }


    public virtual void ApplyEffect(Buff buff)
    {
        if (buff.effectName == "WallBreak")
        {
            canBreakWalls = true;
            Debug.Log($"{name} gained Wall Break buff!");
        }
        else if (buff.effectName == "Immunity")
        {
            Debug.Log($"{name} gained Immunity buff!");
        }
    }


    public bool CanBreakWalls() => canBreakWalls;
}