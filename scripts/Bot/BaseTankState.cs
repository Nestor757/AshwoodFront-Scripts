using UnityEngine;

public abstract class BaseTankState : MonoBehaviour
{
    [SerializeField] protected Transform target;
    [SerializeField] protected bool isActive;

   
    protected virtual void Update()
    {
        if (isActive)
        {
            StateLogic();
        }
    }

    protected virtual void StateLogic()
    {

    }

    public void TunrOn(Transform newTarget)
    {
        target = newTarget;
        isActive = true;
    }

    public void TunrOn()
    { 
        isActive = true;
    }

    public void TunrOff()
    {
        isActive = false;
    }
}
