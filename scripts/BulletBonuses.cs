using UnityEngine;

[RequireComponent (typeof(Bullet))]
public class BulletBonuses : MonoBehaviour
{
    [field: SerializeField] public float speed { get; private set; }
    [field: SerializeField] public int bulletDamage {get; private set;}


}
