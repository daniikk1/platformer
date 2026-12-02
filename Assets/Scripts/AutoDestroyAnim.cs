using System.Collections;
using UnityEngine;

public class AutoDestroyAnim : MonoBehaviour
{
    [SerializeField] private float extraDelay = 0.05f;

    private IEnumerator Start()
    {
        Animator animator = GetComponent<Animator>();
        float waitTime = 0.5f;

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
            if (clips.Length > 0 && clips[0].clip != null)
            {
                waitTime = clips[0].clip.length;
            }
        }

        yield return new WaitForSeconds(waitTime + extraDelay);
        Destroy(gameObject);
    }
}