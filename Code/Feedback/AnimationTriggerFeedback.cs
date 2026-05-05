using DG.Tweening;
using UnityEngine;

public class AnimationTriggerFeedback : Feedback
{
    [SerializeField] private Animator anim;
    private static readonly int IsHitHash = Animator.StringToHash("IsHit");

    public override void PlayFeedback()
    {
        anim.SetBool(IsHitHash, true);

        DOVirtual.DelayedCall(0.5f, () => anim.SetBool(IsHitHash, false));
    }

    public override void StopFeedback()
    {
        anim.SetBool(IsHitHash, false);
    }
}
