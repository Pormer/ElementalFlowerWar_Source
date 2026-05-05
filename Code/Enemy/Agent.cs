using System;
using System.Collections;
using System.Collections.Generic;
using ObjectPooling;
using UnityEngine;

public abstract class Agent : PoolableMono
{
    private float _speed;
    public float Speed
    {
        get => _speed;
        set
        {
            if (value < 0)
            {
                _speed = 0;
                return;
            }

            _speed = value;
        }
    }
    
    #region Compo

    public Health HealthCompo { get; protected set; }
    public DamageCaster DamageCasterCompo { get; protected set; }
    public Rigidbody2D RigidCompo { get; protected set; }
    public CapsuleCollider2D CollidCompo { get; protected set; }
    
    public SpriteRenderer SpriterCompo { get; protected set; }
    public Animator AnimatorCompo { get; protected set; }

    public EnemyStateSO StateData { get; protected set; }
    
    #endregion
    
    public Vector2 MoveDir { get; protected set; }
    public bool IsDead { get; set; }
    public bool IsKnockback { get; set; }
    
    private bool _isDebuff;
    private Coroutine _debuffCoroutine;


    protected virtual void Awake()
    {
        HealthCompo = GetComponent<Health>();

        RigidCompo = GetComponent<Rigidbody2D>();
        CollidCompo = GetComponent<CapsuleCollider2D>();

        DamageCasterCompo = transform.Find("DamageCaster").GetComponent<DamageCaster>();

        SpriterCompo = transform.Find("Visual").GetComponent<SpriteRenderer>();
        AnimatorCompo = transform.Find("Visual").GetComponent<Animator>();
    }
    
    public virtual void OnDisable()
    {
        if(_debuffCoroutine != null)
            StopCoroutine(_debuffCoroutine);

        _isDebuff = false;
        SpriterCompo.color = Color.white;
    }

    public virtual void SetDeadState()
    {
        
    }

    #region Flip Character

    public bool IsFacingRight()
    {
        return Mathf.Approximately(transform.eulerAngles.y, 0);
    }

    public void HandleSpriteFlip(Vector3 targetPosition)
    {
        bool isRight = IsFacingRight();
        if (targetPosition.x < transform.position.x && isRight)
        {
            transform.eulerAngles = new Vector3(0, -180f, 0);
        }
        else if(targetPosition.x > transform.position.x && !isRight) 
        {
            transform.eulerAngles = Vector3.zero;
        }
    }
    #endregion
    
    public void Debuff(float speed, Color color, float time)
    {
        if(_isDebuff) return;

        _isDebuff = true;

        Speed -= speed/100*Speed;

        SpriterCompo.color = color;
        
        if(gameObject.activeSelf)
            _debuffCoroutine = StartCoroutine(ResetDebuff(time));
    }

    private IEnumerator ResetDebuff(float time)
    {
        yield return new WaitForSeconds(time);
        Speed = StateData.speed;
        SpriterCompo.color = Color.white;

        _isDebuff = false;
    }
}
