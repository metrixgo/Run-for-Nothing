using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAn;
    private AudioSource playerAs;
    public float jumpStrength = 15.0f;
    public float gravity = 30.0f;
    private bool onGround = true;
    public bool gameOver = false;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAn = GetComponent<Animator>();
        playerAs = GetComponent<AudioSource>();
        Physics.gravity = new Vector3(0,-gravity,0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && onGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
            onGround = false;
            dirtParticle.Stop();
            playerAn.SetTrigger("Jump_trig");
            playerAs.PlayOneShot(jumpSound);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && !gameOver)
        {
            gameOver = true;
            Debug.Log("Game Over!");
            playerAn.SetBool("Death_b",true);
            playerAn.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtParticle.Stop();
            playerAs.PlayOneShot(crashSound);
        }
        else if (collision.gameObject.CompareTag("Ground") && !gameOver)
        {
            dirtParticle.Play();
            onGround = true;
        }
    }

}
