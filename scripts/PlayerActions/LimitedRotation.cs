using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class LimitedRotation : MonoBehaviour
{
    [SerializeField] private float minAngle; 
    [SerializeField] private float maxAngle;
    [SerializeField] private float speed;
    [SerializeField] private Axis axis;

    private Vector3 targetPosition;
    private Transform targetTransform; 

    void Update()
    {
        if (targetTransform != null)
        {
            targetPosition = targetTransform.position;
        }

      //  transform.LookAt(targetPosition);

        switch (axis)
        {
            case Axis.X:

               /* Vector3 targetDirection = transform.position + new Vector3(0, targetPosition.y, targetPosition.z);
                float angle = Vector3.SignedAngle(transform.forward, targetDirection, Vector3.up);

                if (angle > 0.2f)
                {
                    transform.Rotate(Vector3.left * speed * Time.deltaTime);
                }
                if (angle < -0.2f)
                {
                    transform.Rotate(Vector3.right * speed * Time.deltaTime);
                }

                Vector3 resultVector = transform.localEulerAngles;
                if (transform.localEulerAngles.x > maxAngle)
                {
                    resultVector.x = maxAngle;
                }

                if (transform.localEulerAngles.x < minAngle)
                {
                    resultVector.x = minAngle;
                }

                transform.localEulerAngles = resultVector;*/
            //    print(angle);
               float currentAngleX = transform.localEulerAngles.x;
                if (currentAngleX > 180) currentAngleX -= 360;
                float clampedX = Mathf.Clamp(currentAngleX, minAngle, maxAngle);
                transform.localEulerAngles = new Vector3(clampedX,0,0);
                break;

            case Axis.Y:
                float currentAngleY = transform.localEulerAngles.y;
                if (currentAngleY > 180) currentAngleY -= 360; 
                float clampedY = Mathf.Clamp(currentAngleY, minAngle, maxAngle);
                transform.localEulerAngles = new Vector3(0, clampedY,0);
                break;
        }
    }

    public void SetTarget(Vector3 target)
    {
        targetPosition = target;
        targetTransform = null;
    }
}
