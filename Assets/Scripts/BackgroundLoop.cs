using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    private float startX;
    private float width;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startX = transform.position.x;
        width = GetComponent<BoxCollider>().size.x/2;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < startX-width)
        {
            transform.position = new Vector3(startX,transform.position.y,transform.position.z);
        }
    }
}
