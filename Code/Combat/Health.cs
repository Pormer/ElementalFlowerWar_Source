using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent OnHitEvent;
    public UnityEvent OnDeadEvent;

    [SerializeField] private float maxHealth = 5;

    public float CurrentHealth { get; private set; }
    public Agent Owner { get; private set; }

    private Coroutine _invisivbleCoroutine;
    private bool _isInvincible;

    public void Initialize(Agent owner)
    {
        Owner = owner;
        maxHealth = owner.StateData.health;
        ResetHealth();
    }

    private void OnDisable()
    {
        if(_invisivbleCoroutine != null)
            StopCoroutine(_invisivbleCoroutine);
        StopAllCoroutines();
    }

    public void ResetHealth(bool core = false)
    {
        if (core)
        {
            if(CurrentHealth < maxHealth)
                CurrentHealth++;
        }
        else
        {
            _isInvincible = false;
            CurrentHealth = maxHealth;
        }
    }

    public void TakeDamage(int amount, float knockbackPower)
    {
        if(_isInvincible) return;

        _isInvincible = true;
        _invisivbleCoroutine = StartCoroutine(InvincibleTime());
        
        CurrentHealth -= amount;
        OnHitEvent?.Invoke();

        Knockback(knockbackPower);

        if (CurrentHealth <= 0)
        {
            OnDeadEvent?.Invoke();

            if (Owner != null) Owner.IsDead = true;
        }
    }

    private IEnumerator InvincibleTime()
    {
        yield return new WaitForSeconds(0.2f);
        _isInvincible = false;
    }

    public void Knockback(float knockbackPower)
    {
        if (knockbackPower > 0)
        {
            Owner.IsKnockback = true;
            Owner.RigidCompo.AddForce(Owner.MoveDir.normalized * -knockbackPower, ForceMode2D.Impulse);
            StartCoroutine(StopKnockback());
        }
    }

    IEnumerator StopKnockback()
    {
        yield return new WaitForSeconds(0.5f);
        Owner.IsKnockback = false;

    }

    public float GetNormalizeHealth()
    {
        return CurrentHealth / maxHealth;
    }
}
