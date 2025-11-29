using UnityEngine;

public class SpawnSpell : MonoBehaviour
{
    private void Start()
    {
        Animator animator = GetComponent<Animator>();
        float clipLength = animator.GetCurrentAnimatorStateInfo(0).length;
        Destroy(gameObject, clipLength);
    }

}
