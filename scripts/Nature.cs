using UnityEngine;

public class Nature : MonoBehaviour
{
    [SerializeField] private LayerMask layer;
    [SerializeField] private DropOnDeath drop;
    private void OnTriggerEnter(Collider other)
    {
        if ((layer.value & (1 << other.gameObject.layer)) != 0)
        {
            drop.Drop();
            Destroy(gameObject);
            
        }
    }
    

}
