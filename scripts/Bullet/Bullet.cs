using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private float destroyTime = 5f;
    [Tooltip("Радиус «почти попал" )]
    [SerializeField] private float overshootDistancef = 0.5f;
    [SerializeField] private LayerMask layer;

    private float speed;
    private int bulletDamage;
    private Vector3 targetPosition;
    private bool bulletIsDestroyed = false;
    private Vector3 startPoint;
    private Vector3 previousPosition;
    private Vector3 lastHitPoint;
    private GameObject target;

    public void SetTarget(GameObject target, float speed, Vector3 targetPos, int bulletDamage)
    {
        this.target = target;
        this.bulletDamage = bulletDamage;
        this.speed = speed;
        this.targetPosition = targetPos;
        startPoint = transform.position;
        previousPosition = transform.position;

        BulletBonuses bulletBonuses = GetComponent<BulletBonuses>();
        if (bulletBonuses != null)
        {
            this.bulletDamage += bulletBonuses.bulletDamage;
            this.speed += bulletBonuses.speed;
        }
    }

    private void Awake()
    {
        Destroy(gameObject, destroyTime);
        previousPosition = transform.position;
    }

    private void Update()
    {
        if (bulletIsDestroyed) return;

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        float delta = Time.deltaTime;
        Vector3 move = transform.forward * speed * delta;
        float moveDistance = move.magnitude;

        // Use a raycast/spherecast from previous position to detect hits between frames
        if (HandleBulletCast(previousPosition, move, moveDistance))
            return;

        // No hit: move bullet and update previousPosition
        transform.position += move;
        previousPosition = transform.position;
    }

    private bool HandleBulletCast(Vector3 origin, Vector3 move, float moveDistance)
    {
        Vector3 direction = move.normalized;
        float castDistance = moveDistance + overshootDistancef;

        // First try a Raycast (thin, precise)
        if (Physics.Raycast(origin, direction, out RaycastHit hitInfo, castDistance, layer))
        {
            ProcessHit(hitInfo.collider, hitInfo.point);
            return true;
        }

        // If raycast misses (fast or near), try a SphereCast to catch near-misses
        float sphereRadius = Mathf.Max(0.05f, overshootDistancef * 0.5f);
        if (Physics.SphereCast(origin, sphereRadius, direction, out RaycastHit sphereHit, castDistance, layer))
        {
            ProcessHit(sphereHit.collider, sphereHit.point);
            return true;
        }

        // Fallback: overlap at destination to catch very close targets with different layers
        Vector3 dest = origin + direction * moveDistance;
        Collider[] overlaps = Physics.OverlapSphere(dest, overshootDistancef, layer);
        if (overlaps != null && overlaps.Length > 0)
        {
            ProcessHit(overlaps[0], dest);
            return true;
        }

        return false;
    }

    private void ProcessHit(Component hitComponent, Vector3 hitPoint)
    {
        if (bulletIsDestroyed) return;

        lastHitPoint = hitPoint;

        if (hitComponent != null)
        {
            GameObject hitObject = hitComponent.gameObject;
            if (hitObject.TryGetComponent(out Armor armor))
            {
                armor.TakeDamageArmor(bulletDamage);
            }
            else if (hitObject.TryGetComponent(out HealthComponent hp))
            {
                // In case target has HealthComponent directly
                hp.GetDamage(bulletDamage);
            }
        }

        DestroyBullet();
    }

    private void DestroyBullet()
    {
        if (bulletIsDestroyed) return;

        Vector3 spawnPos = (lastHitPoint != Vector3.zero) ? lastHitPoint : transform.position;
        if (explosionEffect != null)
            Instantiate(explosionEffect, spawnPos, Quaternion.identity);

        bulletIsDestroyed = true;
        Destroy(gameObject);
    }
}