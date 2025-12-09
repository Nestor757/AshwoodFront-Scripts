using UnityEngine;

public class Armor : MonoBehaviour
{
    [SerializeField] private float armor;
    [SerializeField] private float factor;
    //[SerializeField] private GameObject hitInformationPrefab;
    //Fatal hit effect

    private HealthComponent healthComponent;

    private void Start()
    {
        healthComponent = GetComponentInParent<HealthComponent>();
    }

    public void TakeDamageArmor(float damage)
    {
        float resultDamage = damage * factor;
        string displayText = "";
        Color color = Color.white;

        if (armor <= 0)
        {
            factor = 1;
        }

        if (resultDamage > armor)
        {
            resultDamage -= armor;
            armor = 0;
            healthComponent.GetDamage(resultDamage);

            displayText = $"-{(int)resultDamage}";
            print("Броня пробита, damage: " + resultDamage + " множитель:" + factor);
            color = Color.red;
        }
        else if(resultDamage <= armor) 
        {
            displayText = $"-{(int)resultDamage}";

            print("Броня не пробит, damage: " + resultDamage + " множитель: " + factor);
            armor -= resultDamage;
            color = Color.yellow;
        }

        //ShowHitInformation(displayText, color);
    }

    public void IncreaceArmor(int armor)
    {
       // this.armor += armor;
    }

    /*private void ShowHitInformation(string text, Color color)
    {
        if (hitInformationPrefab != null)
        {
            Debug.LogError("there is no hitInfo");
        }

        GameObject hitInfo = Instantiate(hitInformationPrefab, transform.position, Quaternion.identity);
        hitInfo.GetComponent<HitInformation>().Setup(text, color);
    }*/
}
