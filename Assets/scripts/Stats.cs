using UnityEngine;
using TMPro; 

public class EntityStats : MonoBehaviour
{
    [Header("Stats")]
    public float health = 100f;
    public float armor = 50f;

    [Header("UI Display")]
    public TextMeshProUGUI statsText; 

    void Start()
    {
        UpdateUI();
    }

    public void TakeDamage(float damageAmount)
    {
        if (armor > 0)
        {
            armor -= damageAmount;
            if (armor < 0)
            {
                health += armor;
                armor = 0;
            }
        }
        else
        {
            health -= damageAmount;
        }

        health = Mathf.Clamp(health, 0, 100); 

       
        UpdateUI();
    }


    void UpdateUI()
    {
        if (statsText != null)
        {

            string hpDisplay = health.ToString("F0");
            string armorDisplay = armor.ToString("F0");

            statsText.text = $"{gameObject.name}\nHP: {hpDisplay}\nArmor: {armorDisplay}";
        }
    }

    public void TakeGasDamage (float damageAmount)
    {
        health -= damageAmount;
        if (health < 1f) health = 1f; 
        UpdateUI();
    }
}