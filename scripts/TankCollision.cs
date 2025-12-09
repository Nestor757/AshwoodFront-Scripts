using UnityEngine;

public class TankCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Nature nature))
        {           
             Destroy(collision.gameObject);
        }
    }
}

