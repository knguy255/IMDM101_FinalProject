using UnityEngine;

public class constantMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 10f; 

    void Update() {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
