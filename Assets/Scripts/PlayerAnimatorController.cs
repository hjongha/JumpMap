using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void SetRunning(bool isRunning)
    {
        if (animator != null) 
            animator.SetBool("isRunning", isRunning);
    }

    public void TriggerJump()
    {
        if (animator != null)
            animator.SetTrigger("Jump");
    }

    public bool IsRunning()
    {
        // GetBool(애니메이터파라미터이름) -> 파라미터의 값을 알려주는 메소드
        return animator.GetBool("isRunning");
    }
}