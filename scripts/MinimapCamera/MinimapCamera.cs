using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    public Transform tank; 
    public float height = 50f;

    private void LateUpdate()
    {
        transform.position = tank.position + Vector3.up * height;

        transform.rotation = Quaternion.Euler(90f, 0f, -90f);
    }

}