using UnityEngine;
using System;

public class AimingTankState : BaseTankState
{
    public event Action OnTankStartedAiming;
    public event Action OnTankFinishedAiming;

    [SerializeField] private Transform turret;
    [SerializeField] private Transform barrel; // ƒополнительно Ч если нужно крутить вертикально
    [SerializeField] private LayerMask rotateMask;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Aiming Tolerance")]
    [SerializeField] private float horizontalTolerance = 5f; // в градусах
    [SerializeField] private float verticalTolerance = 5f;   // в градусах

    private Vector3 lastKnownPosition;

    private bool isAiming;

    protected override void StateLogic()
    {
        base.StateLogic();
        AimToTarget();
    }

    public void AimToTarget()
    {
        if (target != null)
        {
            lastKnownPosition = target.position;
        }

        Vector3 directionToTarget = lastKnownPosition - turret.position;
        if (directionToTarget.sqrMagnitude < 0.001f)
            return;

        // --- √оризонтальное вращение (турель) ---
        Vector3 horizontalDirection = directionToTarget;
        horizontalDirection.y = 0;
        Quaternion targetTurretRotation = Quaternion.LookRotation(horizontalDirection);
        turret.rotation = Quaternion.RotateTowards(turret.rotation, targetTurretRotation, rotationSpeed * Time.deltaTime);

        // --- ¬ертикальное вращение (если нужно) ---
        if (barrel != null)
        {
            Vector3 localTargetDir = turret.InverseTransformDirection(directionToTarget.normalized);
            float angleX = Mathf.Atan2(localTargetDir.y, localTargetDir.z) * Mathf.Rad2Deg;
            Vector3 barrelEuler = barrel.localEulerAngles;
            barrelEuler.x = Mathf.MoveTowardsAngle(barrelEuler.x, -angleX, rotationSpeed * Time.deltaTime);
            barrel.localEulerAngles = barrelEuler;
        }

        // --- ѕроверка на допустимый угол ---
        float horizontalAngle = Vector3.Angle(turret.forward, horizontalDirection.normalized);
        float verticalAngle = 0f;
        if (barrel != null)
        {
            Vector3 barrelForward = barrel.forward;
            verticalAngle = Vector3.Angle(barrelForward, directionToTarget.normalized);
        }

        if (horizontalAngle <= horizontalTolerance && verticalAngle <= verticalTolerance)
        {
            if (isAiming)
            {
                isAiming = false;
                OnTankFinishedAiming?.Invoke();
            }
        }
        else
        {
            if (!isAiming)
            {
                isAiming = true;
                OnTankStartedAiming?.Invoke();
            }
        }
    }

   /* public class AimingTankState : BaseTankState
    {
        public event Action OnTankStartedAiming;
        public event Action OnTankFinishedAiming;

        [SerializeField] private Transform turret;
        [SerializeField] private LayerMask rotateMask;
        [SerializeField] private int rotationSpeed;

        protected float minAimAngle;
        private Vector3 lastKnownPosition;

        protected override void StateLogic()
        {
            base.StateLogic();
            AimToTarget();
        }

        public void AimToTarget()
        {
            if (target != null)
            {
                lastKnownPosition = target.position;
            }

            Vector3 directionToTarget = lastKnownPosition - turret.position;
            directionToTarget.y = 0;

            if (directionToTarget.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                turret.rotation = Quaternion.RotateTowards(turret.rotation, targetRotation, rotationSpeed * Time.deltaTime);

                float angleToTarget = Vector3.Angle(turret.forward, directionToTarget);

                if (Mathf.Abs(angleToTarget) <= minAimAngle)
                {
                    OnTankFinishedAiming?.Invoke();
                }
                else
                {
                    OnTankStartedAiming?.Invoke();
                }
            }
        }

    }*/
}