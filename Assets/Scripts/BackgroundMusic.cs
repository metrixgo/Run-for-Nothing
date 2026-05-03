using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private PlayerController script;
    private AudioSource ads;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        script = GameObject.Find("Player").GetComponent<PlayerController>();
        ads = GetComponent<AudioSource>();
        ads.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if(script.gameOver) ads.Stop();
    }
}
