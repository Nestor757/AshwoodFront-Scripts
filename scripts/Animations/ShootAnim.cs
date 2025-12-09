using UnityEngine;

public class ShootAnim : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Shooting shooting;

    private void Start()
    {
        shooting.OnShoot += Shooting_OnShoot;
    }

    private void Shooting_OnShoot()
    {
        animator.SetTrigger("Shoot");
    }
}
