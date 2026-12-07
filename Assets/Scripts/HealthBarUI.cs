using UnityEngine;

public class HealthBarUI : MonoBehaviour
{

    public float health = 270f; // max health (width of the health bar)
    public GameObject gameOverUI; 

    [SerializeField]
    RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        health = rectTransform.rect.width;
    }

    void Update()
    {
        // Decrease health over time
        if (health > 0) 
        {
            health -= Time.deltaTime * 10f;
            UpdateHealthBar();
        }

        // else display "Game Over" UI 
        else
        {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // Method to add health to the health bar from the UnityPlayerController script
    public void AddHealth(float amount)
    {
        health += amount;
        if (health > 270f)
        {
            health = 270f;
        }

        UpdateHealthBar();
        Debug.Log("Health added: " + amount + ", New Health: " + health);
    }

    // Method to stop the health bar from updating
    public void StopHealthBar()
    {
        enabled = false; 
    }

    private void UpdateHealthBar()
    {
        rectTransform.sizeDelta = new Vector2(health, rectTransform.sizeDelta.y);
    }


}