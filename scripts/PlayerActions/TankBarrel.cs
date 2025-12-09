using MiniTanks;
using UnityEngine;

[RequireComponent(typeof(LimitedRotation))]
public class TankBarrel : MonoBehaviour
{
    private LimitedRotation limitedRotation;
    private TankTargeting tankTargeting;

    private void Start()
    {
        limitedRotation = GetComponent<LimitedRotation>();
        tankTargeting = GameManager.Instance.Player.GetComponent<TankTargeting>();
    }

    private void Update()
    {
        limitedRotation.SetTarget(tankTargeting.GetTargetPostion());
    }
}
