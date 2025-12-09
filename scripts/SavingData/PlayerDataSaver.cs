using UnityEngine;

public class PlayerDataSaver : MonoBehaviour, ISavible
{
    public int bulletCount { get; private set; }
    private const string bulletCountKey = "BulletCount";
    private const string positionKey = "Position";
    private const string rotationKey = "Rotation";

    [SerializeField] private Shooting shooting;
    [SerializeField] private Player player;

    public void Load()
    {
        bulletCount = ES3.Load(bulletCountKey, 50);
        shooting.SetAmmo(bulletCount);
        player.transform.position = ES3.Load(positionKey, player.transform.position);
        player.transform.rotation.SetEulerAngles(ES3.Load(rotationKey, player.transform.rotation.eulerAngles));
    }

    public void Save()
    {
        bulletCount = shooting.GetAmmo();
        ES3.Save<int>(bulletCountKey, bulletCount);
    }

    
}
