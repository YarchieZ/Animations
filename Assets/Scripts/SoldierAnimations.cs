using UnityEngine;
using UnityEngine.InputSystem;

public class SoldierAnimations : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Key attackKey;
    [SerializeField] private Key hurtKey;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard[attackKey].wasPressedThisFrame)
        {
            animator.Play("Attack", 0, 0f);
        }
        else if (keyboard[hurtKey].wasPressedThisFrame)
        {
            animator.Play("Hurt", 0, 0f);
        }
    }
}
