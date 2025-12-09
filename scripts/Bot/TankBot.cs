using MiniTanks;
using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using Unity.VisualScripting;

public class TankBot : MonoBehaviour
{    
    [SerializeField] public State currentState;
    
    [SerializeField] private Transform patrolZoneTransform;
    [SerializeField] private float patrolRadius;
    [SerializeField] private float distanceToPoint;

    private Vector3 patrolPosition = Vector3.zero;
    private Vector3 randomPoint;
    

    private NavMeshAgent agent;
    private AITargeting targeting;
    private Shooting botShooting;
    private AimingTankState aiming;

    private Transform target;
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        targeting = GetComponentInChildren<AITargeting>();
        botShooting = GetComponent<Shooting>();    
        aiming = GetComponent<AimingTankState>();

        if (targeting == null)
        {
            Debug.LogError("ITargeting isn't on object");
            return;
        }
        targeting.OnTargetFound += ITargeting_OnTargetFound;
        targeting.OnTargetLost += Targeting_OnTargetLost;

        aiming.OnTankFinishedAiming += Aiming_OnTankFinishedAiming;
        aiming.OnTankStartedAiming += Aiming_OnTankStartedAiming;
    }
    
    private void Aiming_OnTankStartedAiming()
    {
        botShooting.TunrOff();
    }

    private void Aiming_OnTankFinishedAiming()
    {
        botShooting.TunrOn();
    }

    private void Targeting_OnTargetLost()
    {
        currentState = State.Patrol;
        aiming.TunrOff();
    }

    private void ITargeting_OnTargetFound(Transform obj)
    {
        currentState = State.MoveToTarget;
        aiming.TunrOn(obj.transform);
        target = obj;       
    }
   
    private void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                break;
            case State.Patrol:
                Patroling();
                break;
            case State.MoveToTarget:
                MoveToTarget();
                break;               
        }
    }

    public void Patroling()
    {
        if (patrolPosition == Vector3.zero)
        {
            FindRandomPoint();
        }
        else
        {
            agent.SetDestination(patrolPosition);
            if (Vector3.Distance(transform.position, randomPoint) < distanceToPoint)
            {
                patrolPosition = Vector3.zero;
            }
        }
    }

    public void FindRandomPoint()
    {
        Vector3 randomVector = new Vector3(Random.Range(-patrolRadius, patrolRadius),
                                   0,
                                   Random.Range(-patrolRadius, patrolRadius));

        randomPoint = patrolZoneTransform.position + randomVector;

        if (IsPointReachable(randomPoint))
        {
            patrolPosition = randomPoint;
            return;
        }
    }

    private bool IsPointReachable(Vector3 point)
    {
        NavMeshPath path = new NavMeshPath();
        agent.CalculatePath(point, path);
        return path.status == NavMeshPathStatus.PathComplete;
    }

    public enum State
    {
        Idle,
        Patrol,
        MoveToTarget,
    }

    private void MoveToTarget()
    {
        agent.SetDestination(target.position);
    }

    public Transform GetTarget()
    {
        return target;
    }
}

