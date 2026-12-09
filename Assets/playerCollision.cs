using UnityEngine;

public class playerCollision : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject bananaCounterUI;

    public void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("movingCar")) {
            if (bananaCounterUI != null) {
                bananaCounterUI.SetActive(false);
            }
            gameOverUI.SetActive(true);
            Time.timeScale = 0f; 
        }
    }
}
