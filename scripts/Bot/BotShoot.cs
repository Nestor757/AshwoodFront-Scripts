using MiniTanks;
using UnityEngine;
using System.Collections;

public class BotShoot : BaseTankState
{
    [SerializeField] private Transform shootPoint;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject ShootEffect;
    [SerializeField] private float shootSpeed;
    [SerializeField] private int damage;

    [SerializeField] private Vector3 recoilVector;

    private AimingTankState botAiming;

    //   [SerializeField] private Animator animator;

    private void Start()
    {
        botAiming = GetComponent<AimingTankState>();
    }

    public void Shoot()
    {       
        Vector3 randomRecoilVector = new Vector3(Random.Range(-recoilVector.x, recoilVector.x),
                                                 Random.Range(-recoilVector.y, recoilVector.y),
                                                 Random.Range(-recoilVector.z, recoilVector.z));
        
         Instantiate(ShootEffect, shootPoint.transform.position, shootPoint.transform.rotation);
         GameObject spawnedBullet = Instantiate(bulletPrefab, shootPoint.transform.position, shootPoint.transform.rotation);

         spawnedBullet.transform.eulerAngles += randomRecoilVector;

       //  spawnedBullet.GetComponent<Bullet>().SetTarget(shootSpeed, damage, botAiming.);               
             
         Debug.Log("Попадание в игрока!");                                
    }

  
}
