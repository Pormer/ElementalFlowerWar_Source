using System;
using System.Collections;
using ObjectPooling;
using UnityEngine;

public class Enemy : Agent
{
    [SerializeField] private Vector3 targetTrm;

    private Coroutine _attackCoroutine;

    private bool _isAttack;
    public bool DeadByDeadZone { get; private set; }
    
    public void Initialize(EnemyStateSO state)
    {
        StateData = state;
        Speed = state.speed;
        
        HealthCompo.Initialize(this);
        
        CollidCompo.size = state.size;
        CollidCompo.direction = state.collDirection;
        
        SpriterCompo.sprite = state.sprite;
        AnimatorCompo.runtimeAnimatorController = state.animController;
        
    }

    private void Update()
    {
        if(IsDead || IsKnockback) return;
        
        MoveDir = targetTrm - transform.position;

        RigidCompo.velocity = MoveDir.normalized * Speed;
    }

    private void LateUpdate()
    {
        HandleSpriteFlip(targetTrm);
        Attack();
    }

    public override void OnDisable()
    {
        base.OnDisable();
        
        if(gameObject.TryGetComponent(out DissolveEffect dissolve))
            Destroy(dissolve);
    }

    private void Attack()
    {
        if(_isAttack) return;
        
        DamageCasterCompo.CastDamage(1, 0);
        _isAttack = true;
        _attackCoroutine = StartCoroutine(AttackCoroutine());
    }
    
    IEnumerator AttackCoroutine()
    {
        yield return new WaitForSeconds(1f);
        
        if(IsDead) yield break;
        _isAttack = false;
    }

    public override void ResetItem()
    {
        IsDead = false;
        _isAttack = false;

        IsKnockback = false;
        DeadByDeadZone = false;
    }
    
    public void DeadZone()
    {
        DeadByDeadZone = true;
    }

    /*public void ChangeAttack(bool value)
    {
        _isAttack = value;
    }*/
}
