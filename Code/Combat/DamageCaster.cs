using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    public ContactFilter2D filter;
    public float dammgeRadius;
    public int detectCount = 1;

    private Collider2D[] _colliders;

    private void Awake()
    {
        _colliders = new Collider2D[detectCount];
    }

    public bool CastDamage(int damage, float KnockbackPower)
    {
        int cnt = Physics2D.OverlapCircle(transform.position, dammgeRadius, filter, _colliders);

        for (int i = 0; i < cnt; i++)
        {
            if (_colliders[i].TryGetComponent(out Health health))
            {
                Vector2 direction = _colliders[i].transform.position - transform.position;

                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, direction.magnitude,
                    filter.layerMask);
                health.TakeDamage(damage, KnockbackPower);
            }
        }
        return cnt > 0;
    }
    
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dammgeRadius);
        Gizmos.color = Color.white;
    }
    #endif
}
