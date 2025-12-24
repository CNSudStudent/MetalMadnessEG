/* using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI Settings")]
    public Text healthText; // Drag your UI Text object here in the Inspector

    private float healTimer = 0f;
    public float healInterval = 5f; // heal every 5 seconds
    public int healAmount = 10;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void Update()
    {
        // Auto-heal if not at full HP
        if (currentHealth < maxHealth)
        {
            healTimer += Time.deltaTime;
            if (healTimer >= healInterval)
            {
                Heal(healAmount);
                healTimer = 0f;
            }
        }
        else
        {
            healTimer = 0f; // reset if full HP
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealthUI();
        Debug.Log("Player took damage! HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        UpdateHealthUI();
        Debug.Log("Player healed! HP: " + currentHealth);
    }

    void Die()
    {
        Debug.Log("Player Died!");
        SceneManager.LoadScene(0);
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
        }
    }
}


using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public float healInterval = 5f;
    public int healAmount = 10;

    void Start()
    {
        currentHealth = maxHealth;
        StartCoroutine(HealOverTime());
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    IEnumerator HealOverTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(healInterval);

            if (currentHealth < maxHealth)
            {
                currentHealth += healAmount;
                currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            }
        }
    }
}

*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public Text healthText;   // LEGACY UI TEXT

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthText();
        StartCoroutine(Heal());
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthText();

        if (currentHealth == 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    IEnumerator Heal()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            if (currentHealth < maxHealth)
            {
                currentHealth += 10;
                currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
                UpdateHealthText();
            }
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
        }
    }
}


