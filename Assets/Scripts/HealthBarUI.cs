using UnityEngine;

public class HealthBarUI : MonoBehaviour
{

    public float health = 270f;

    [SerializeField]
    RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        health = rectTransform.rect.width;
        Debug.Log("Width: " + health);
    }

    void Update()
    {
        if (health > 0)
        {
            health -= Time.deltaTime * 10f;
            rectTransform.sizeDelta = new Vector2(health, rectTransform.sizeDelta.y);
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectible"))
        {
            health += 50f;
        }
    }
}