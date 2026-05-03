using UnityEngine;

public class SpawnLogic : MonoBehaviour
{
    public float spawnSpeed = 1.0f;
    public GameObject obstacle;
    private PlayerController script;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", 1.0f, spawnSpeed);
        script = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObstacle()
    {
        if(!script.gameOver) Instantiate(obstacle, transform.position, obstacle.transform.rotation);
    }

}
