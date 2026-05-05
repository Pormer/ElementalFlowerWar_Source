using System.Collections.Generic;
using System.Linq;
using DG.Tweening;

public class KnockbackFeedback : Feedback
{
    private List<Enemy> _enemys = new List<Enemy>();
    
    public override void PlayFeedback()
    {
        _enemys = PoolManager.Instance.GetComponentsInChildren<Enemy>().ToList();

        FlowerManager.Instance.StopAim();
        
        foreach (var item in _enemys)
        {
            item.transform.DOMove(item.MoveDir.normalized * -7, 1.5f).SetEase(Ease.OutQuint);
        }
    }

    public override void StopFeedback()
    {
    }
}
