using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    private Animator bulletAnim;
    private bool onscene = true;
    PlayerController playerScript;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletAnim = GetComponent<Animator>();
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }


    void Update()
    {
        rb.linearVelocity = new Vector2(speed, 0);
    }

    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if(collider2D.gameObject.CompareTag("Player"))
        {
            onscene = false;
            speed = 0;
            bulletAnim.SetBool("isExploding", true);
            GetComponent<Collider2D>().enabled = false;
            Invoke("DestroyBullet", 1f);
        }
        if(collider2D.gameObject.name == "Player")
        {
            playerScript.Die();
        }
        if(collider2D.gameObject.name == "shieldCheck")
        {
            speed = 0;
            bulletAnim.SetBool("isExploding", true);
            GetComponent<Collider2D>().enabled = false;
            GameObject.Find("Manager").GetComponent<managerText>().ShieldSound();
            Invoke("DestroyBullet", 1f);
        }
        if(collider2D.CompareTag("WallCap"))
        {
            speed = 0;
            bulletAnim.SetBool("isExploding", true);
            GetComponent<Collider2D>().enabled = false;
            Invoke("DestroyBullet", 1f);
        }
    }

    public void DestroyBullet()
    {
            Destroy(gameObject);
    }
}
