using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb2d;
    public float speed, jumpForce;
    private Vector2 direction;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public bool isGrounded = false, isBlocking = false, isDead = false, isAttacking = false;
    public InputActionReference moveAction; // referencia para llamar el inputsystem
    public string playerState = "Idle"; // estado del jugador, por defecto Idle
    public GameObject shieldCheck, attackCheck;
    ResetScene resetSceneScript;
    public Vector3 respawnPoint;
    private Animator keepPlayingAnim;


    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        resetSceneScript = GameObject.FindGameObjectWithTag("ResetScene").GetComponent<ResetScene>();
        respawnPoint = transform.position; // guardamos la posicion inicial del jugador como punto de respawn
        keepPlayingAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if(isDead == false)
        {
            direction = moveAction.action.ReadValue<Vector2>(); // obtenemos el valor del input horizontal
            if(direction.x < 0) transform.localScale = new Vector2(-1,1);
            else if(direction.x > 0) transform.localScale = new Vector2(1,1); 
        }

        isGrounded = Physics2D.Linecast(transform.position, groundCheck.position, groundLayer); // verificamos si el jugador esta tocando el suelo con un linecast

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded == true && isDead == false && isBlocking == false && isAttacking == false) // si se presiona espacio, saltamos
        {
            rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            GameObject.Find("Manager").GetComponent<managerText>().JumpSound();
        }

        if(isGrounded == true && isBlocking == false && isDead == false && isAttacking == false) // si el jugador esta en el suelo, no bloqueando, no muerto y no atacando, cambiamos el estado a Run o Idle dependiendo si se mueve o no
        {
            if(direction != Vector2.zero) playerState = "Run"; // si el jugador se mueve, cambiamos el estado a Run
            else if (direction == Vector2.zero) playerState = "Idle"; // si no se mueve, volvemos al estado Idle
        }
        else
        {
            if(rb2d.linearVelocityY > 0) playerState = "Jump"; // si el jugador esta saltando, cambiamos el estado a Jump
            else if(rb2d.linearVelocityY < 0) playerState = "Fall"; // si el jugador esta cayendo, cambiamos el estado a Fall
        }

        if(Keyboard.current.qKey.wasPressedThisFrame && isGrounded == true && isDead == false && isAttacking == false) // si se presiona Q, bloqueamos
        {
            isBlocking = true;
            playerState = "Block";
            shieldCheck.SetActive(true);
        }
        else if(Keyboard.current.qKey.wasReleasedThisFrame && isGrounded == true && isDead == false) // si se suelta Q, desbloqueamos
        {
            isBlocking = false;
            playerState = "Idle";
            shieldCheck.SetActive(false);
        }

        if(Mouse.current.leftButton.wasPressedThisFrame && isGrounded == true && isBlocking == false && isDead == false) // si se presiona click izquierdo, atacamos
        {
            isAttacking = true;
            playerState = "Attack";
            attackCheck.SetActive(true);
            GameObject.Find("Manager").GetComponent<managerText>().PlayerAttackSound();
            Invoke("IsnotAttacking", 0.8f); // despues de 0.8 segundos, dejamos de atacar
        }
    }

    void FixedUpdate()
    {
        if(isBlocking == false && isDead == false && isAttacking == false) // si no estamos bloqueando, muertos o atacando, nos movemos
        {
            rb2d.linearVelocity = new Vector2(direction.x * speed, rb2d.linearVelocity.y); // movemos el rigidbody con la velocidad calculada
        }
        else
        {
            rb2d.linearVelocity = new Vector2(direction.x * 0, rb2d.linearVelocity.y);
        }
    }

    private void IsnotAttacking()
    {
        isAttacking = false;
        //playerState = "Idle";
        attackCheck.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Death zone") // si el jugador toca una zona de muerte, muere
        {
            transform.position = respawnPoint; // volvemos al punto de respawn
        }
        else if (other.gameObject.tag == "checkPoint") // si el jugador toca un punto de control, se reinicia la escena
        {
            respawnPoint = other.transform.position; // actualizamos el punto de respawn al nuevo checkpoint
        }
    }
    public void Die()
    {
        isDead = true;
        playerState = "Death";
        //GetComponent<Collider2D>().enabled = false;
        Invoke("KeepPlaying", 2f);
        
    }

    public void KeepPlaying()
    {
        isDead = false;
        keepPlayingAnim.SetBool("keepPlaying", true);
        playerState = "Idle";
        transform.position = respawnPoint;
        Invoke("ResetKeepPlaying", 0.5f);
    }

    public void ResetKeepPlaying()
    {
        keepPlayingAnim.SetBool("keepPlaying", false);
    }
}
    
    
