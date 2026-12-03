using UnityEngine;

public class playerCollision : MonoBehaviour
{
    public GameObject gameOverUI;

    public void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("movingCar")) {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f; 
        }
    }
}
