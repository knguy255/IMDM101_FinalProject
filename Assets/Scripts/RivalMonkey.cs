using UnityEngine;
using UnityEngine.AI;


public class RivalMonkey : MonoBehaviour
{

    private GameObject collectible;
    private NavMeshAgent navMeshAgent;
    private int bananaCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        collectible = GameObject.FindWithTag("Collectible");
        navMeshAgent.SetDestination(collectible.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectible"))
        {
            other.gameObject.SetActive(false);
            bananaCount++;
            Debug.Log("Bananas collected: " + bananaCount + " / enemy");
        }
    }

    public int GetBananaCount()
    {
        return bananaCount;
    }

}
