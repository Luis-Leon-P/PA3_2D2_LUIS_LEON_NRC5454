using UnityEngine;

public class EnemyAnimations : MonoBehaviour
{
    private Animator enemyAnim;
    private Enemy enemy;

    void Start()
    {
        enemyAnim = GetComponent<Animator>();
        enemy = GetComponent<Enemy>();
    }

    void Update()
    {
        switch(enemy.enemyState)
        {
            case "Idle": enemyAnim.SetInteger("enemyState", 0); break;
            case "Attack": enemyAnim.SetInteger("enemyState", 1); break;
            case "Hurt": enemyAnim.SetInteger("enemyState", 2); break;
            case "Death": enemyAnim.SetInteger("enemyState", 3); break;
        }
    }
}
