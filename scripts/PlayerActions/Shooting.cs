using System;
using System.Collections;
using System.Net.Sockets;
using UnityEngine;

public class Shooting : BaseTankState
{
    public event Action OnShoot;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private GameObject bulletPrefab;
    private int ammo;
    [SerializeField] private int bulletSpeed;
    [SerializeField] private int bulletMinDamage;
    [SerializeField] private int bulletMaxDamage;
    [SerializeField] private GameObject effect;
    [SerializeField] private LayerMask targetLayer;

    [SerializeField] private float shootCooldown;

    private bool cooldownEnded = true;
    private TankBot tankBot;
    private SaveManager saveManager;

    private void Start()
    {
        //із сейв менеджера дістати плеєрдатасейв і додати аммо 
        saveManager = GameManager.Instance.SaveManager;
        

        if (TryGetComponent(out TankBot tankBot))
        {
            this.tankBot = tankBot;
        } 
    }

    protected override void StateLogic()
    {
        base.StateLogic(); 
        Shoot();
    }

    public void SetAmmo(int ammo)
    {
         this.ammo = ammo;
    }

    public int GetAmmo()
    {
        return ammo;
    }

    public void Shoot()
    {
        if (!cooldownEnded ||  ammo <= 0)
        {
            return;
        }
        int randomDamage = UnityEngine.Random.Range(bulletMinDamage, bulletMaxDamage + 1);

        OnShoot?.Invoke();

        Ray ray = tankBot == null ? Camera.main.ScreenPointToRay(Input.mousePosition) : new Ray(transform.position, tankBot.GetTarget().transform.position);
        if (Physics.Raycast(ray, out RaycastHit hitPoint, float.MaxValue, targetLayer))
        {                    
            GameObject spawnedBullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
            Instantiate(effect, shootPoint.position, shootPoint.rotation);
         
            Bullet bullet = spawnedBullet.GetComponent<Bullet>();
            bullet.SetTarget(hitPoint.transform.gameObject, bulletSpeed, hitPoint.point, randomDamage); 

            StartCoroutine(HandleShootCooldown());
        
            ammo--;
        }
    }

    public IEnumerator HandleShootCooldown()
    {
        cooldownEnded = false;

        yield return new WaitForSeconds(shootCooldown);

        cooldownEnded = true;
    }

    public void IncreaceDamage(int damage)
    {
        //this.bulletDamage += damage;
    }
}



