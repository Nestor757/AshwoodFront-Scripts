using UnityEngine;

public class TankTargeting : MonoBehaviour
{   
    [SerializeField] private LayerMask targetingMask;

    private Camera mainCamera;

    private Vector3 targetPostion;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Ray cursorRay = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(cursorRay, out RaycastHit raycastHit, float.MaxValue, targetingMask))
        {
            targetPostion = raycastHit.point;
        }
    }

    public Vector3 GetTargetPostion()
    {
        return targetPostion;
    }
}
