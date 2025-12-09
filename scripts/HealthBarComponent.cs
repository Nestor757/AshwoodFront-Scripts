using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HealthBarComponent : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI maxHealthText;
    
    private HealthComponent healthComponent;

    private void Start()
    {
        healthComponent = GetComponentInParent<HealthComponent>();
        healthComponent.OnHealthChanged += Health_OnHealthChanged;
    }

    private void Health_OnHealthChanged(object sender, HealthComponent.OnHealthChangedEventArgs e)
    {
        barImage.fillAmount = e.HPNormalized;
        healthText.text = e.health;
        maxHealthText.text = e.maxHealth;

        if (e.HPNormalized <= 0f)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
