using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10.0f;
    public float xBound = -5;
    private PlayerController script;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        script = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!script.gameOver) transform.Translate(Vector3.left*speed*Time.deltaTime);
        if(transform.position.x<xBound) Destroy(gameObject);
    }
}
