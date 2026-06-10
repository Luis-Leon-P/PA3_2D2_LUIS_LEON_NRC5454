using UnityEngine;

public class AttackRange : MonoBehaviour
{
    public int cap = 0;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            
            if (cap < 1)
            {
                GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>().canAttack = true;
            }
            if(cap < 2)
            {
                GameObject.FindGameObjectWithTag("Enemy2").GetComponent<Enemy>().canAttack = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
            if(cap < 1)
            {
                GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>().canAttack = false;
            }
            if (cap < 2)
            {
                GameObject.FindGameObjectWithTag("Enemy2").GetComponent<Enemy>().canAttack = false;
            }
    }

    /*public void DesactivateCollider()
    {
        boxCollider.enabled = false;
    }*/
}
