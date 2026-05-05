using System.Collections;
using DG.Tweening;
using ObjectPooling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Boss : Agent
{
    [SerializeField] private EnemyStateSO childStateData;

    private Coroutine _spawnCoroutine;

    private Vector3 _originalVec;
    public Vector3 targetTrm;    // 원운동 중심점
    public float radius = 2.0f; // 반지름
    private float _angle;
    
    private float _health;


    private bool _isSpawnWaitTime;
    private bool _isDash;
    private bool _isAttack;

    [SerializeField] private Material originMat;
    [SerializeField] private SoundSO bossSpawnSoundData;

    
    [Header("Child")]
    [SerializeField] private Material childMat;

    [SerializeField] private SoundSO childSpawnSoundData;
    private Material _saveAppearMat;
    private DissolveEffect _dissolve;
    

    public void Initialize(EnemyStateSO state)
    {
        StateData = state;
        Speed = state.speed;
        _health = state.health;

        HealthCompo.Initialize(this);

        CollidCompo.size = state.size;

        SpriterCompo.sprite = state.sprite;
        AnimatorCompo.runtimeAnimatorController = state.animController;

        _originalVec = transform.position;

        _dissolve = GetComponent<DissolveEffect>();

        _dissolve.Dissolve(false);
        
        SoundPlayer soundPlayer = PoolManager.Instance.Pop(PoolingType.SoundPlayer) as SoundPlayer;
        soundPlayer.PlaySound(bossSpawnSoundData);

        DOVirtual.DelayedCall(1f, () => 
        {
            _saveAppearMat = SpriterCompo.material;
            SpriterCompo.material = originMat; 
        });
    }

    void Update()
    {
        if (HealthCompo.CurrentHealth <= _health / 2 && !_isDash)
        {
            AttackState();
            _isAttack = true;
            return;
        }
        
        if(!_isAttack) MoveState();
    }

    private void LateUpdate()
    {
        HandleSpriteFlip(targetTrm);
    }

    public override void OnDisable()
    {
        base.OnDisable();
        transform.DOKill();
    }

    private void MoveState()
    {
        _angle += Speed * Time.deltaTime;
        transform.position = targetTrm + new Vector3(Mathf.Cos(_angle), Mathf.Sin(_angle) / 2, 0) * radius;

        if(!_isSpawnWaitTime)
            _spawnCoroutine = StartCoroutine(SpawnChild(5));
    }

    private IEnumerator SpawnChild(int spawnCount)
    {
        _isSpawnWaitTime = true;
        for (int i = 0; i < spawnCount; i++)
        {
            yield return new WaitForSeconds(0.5f);
            if(_isAttack) yield break;
            
            Enemy enemy = PoolManager.Instance.Pop(PoolingType.Enemy) as Enemy;
            enemy.transform.position = transform.position;
            enemy.Initialize(childStateData);

            enemy.SpriterCompo.material = childMat;

            enemy.Debuff(100, Color.white, 1);
            DissolveEffect dissolve = enemy.AddComponent<DissolveEffect>();
            dissolve.Dissolve(false);

            SoundPlayer soundPlayer = PoolManager.Instance.Pop(PoolingType.SoundPlayer) as SoundPlayer;
            soundPlayer.PlaySound(childSpawnSoundData);
        }
        
        StartCoroutine(SpawnDelay());
    }

    private IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(Random.Range(5f, 6.5f));
        _isSpawnWaitTime = false;
    }

    private void AttackState()
    {
        if(IsDead) return;

        _originalVec = transform.position;

        RigidCompo.velocity = MoveDir.normalized * (Speed * 2);
        transform.DOMove(targetTrm, 2).SetEase(Ease.InExpo)
            .OnStart(() => _isDash = true)
            .OnComplete(() =>
            {
                DamageCasterCompo.CastDamage(1, 0);
                DOVirtual.DelayedCall(1.5f, () => transform.DOMove(_originalVec, 2)
                    .SetEase(Ease.OutQuint)
                    .OnComplete(() => _isAttack = false));
            });
    }

    public override void ResetItem()
    {
        
    }

    public override void SetDeadState()
    {
        base.SetDeadState();

       SpriterCompo.material = _saveAppearMat;
        _dissolve.Dissolve(true);
    }
}
