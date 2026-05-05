using System.Collections;
using System.Collections.Generic;
using ObjectPooling;
using UnityEngine;

public class AddExpFeedback : Feedback
{
    [SerializeField] private int wantExp;
    [SerializeField] private Transform spawnTrm;

    private Enemy _enemy;
    private void Awake()
    {
        _enemy = GetComponentInParent<Enemy>();
    }
    public override void PlayFeedback()
    {
        if (_enemy.DeadByDeadZone) return;

        EXPManager.Instance.AddExp(wantExp);

        ExpEffect effect = PoolManager.Instance.Pop(PoolingType.Exp) as ExpEffect;
        effect.PlayEffect(transform.position);
    }

    public override void StopFeedback()
    {
    }
}
