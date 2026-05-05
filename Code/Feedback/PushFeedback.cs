using DG.Tweening;
using ObjectPooling;
using UnityEngine;

public class PushFeedback : Feedback
{
    [SerializeField] private float coolTime;
    public override void PlayFeedback()
    {
        DOVirtual.DelayedCall(coolTime, () =>
        {
            PoolManager.Instance.Push(transform.parent.GetComponent<PoolableMono>());

        });
    }

    public override void StopFeedback()
    {
        
    }
}
