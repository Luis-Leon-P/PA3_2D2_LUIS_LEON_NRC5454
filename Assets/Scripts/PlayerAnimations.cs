using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    private Animator anim;
    private PlayerController Player;

    void Start()
    {
        anim = GetComponent<Animator>();
        Player = GetComponent<PlayerController>();
    }

    void Update()
    {
        switch(Player.playerState) // dependiendo del estado del jugador, cambiamos la animacion
        {
            case "Idle": anim.SetInteger("State", 0); break; // si el estado es Idle, ponemos la animacion Idle
            case "Run": anim.SetInteger("State", 1); break; // si el estado es Run, ponemos la animacion Run
            case "Jump": anim.SetInteger("State", 2); break; // si el estado es Jump, ponemos la animacion Jump
            case "Fall": anim.SetInteger("State", 3); break; // si el estado es Fall, ponemos la animacion Fall 
            case "Block": anim.SetInteger("State", 4); break; // si el estado es Block, ponemos la animacion Block
            case "Attack": anim.SetInteger("State", 5); break; // si el estado es Attack, ponemos la animacion Attack
            case "Death": anim.SetInteger("State", 6); break; // si el estado es Death, ponemos la animacion Death
        }
    }
}
