using UnityEngine;

public class bird : MonoBehaviour
{
    
    public GameManager gameManager;
    public SoundManager soundManager;
    public bool isDead = false;
    public float speed = 10f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        soundManager.initAudio(GetComponent<AudioSource>());
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            rb.linearVelocity = Vector2.up*speed;
            soundManager.PlaySound(soundManager.flap);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        

        isDead = true;
        gameManager.GameOver();
        soundManager.PlaySound(soundManager.smash);
    }
}
