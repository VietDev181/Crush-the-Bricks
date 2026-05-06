using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTrigger = "Attack";

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void PlayAttack()
    {
        if (animator == null) return;
        animator.ResetTrigger(attackTrigger);
        animator.SetTrigger(attackTrigger);
    }
}
