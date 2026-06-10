using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform shootSpawner;
    public GameObject bullet;
    private float timer;
    public int enemyLife = 3;
    public bool isDead = false;
    public bool isHurt = false;
    public bool canAttack = false;
    public string enemyState = "Idle";
    public CapsuleCollider2D capsule;
    AttackRange attackRangeScript;
    
    void Start()
    {
        attackRangeScript = GameObject.FindGameObjectWithTag("AttackRange").GetComponent<AttackRange>();
    }

    void Update()
    {
        if(isDead == false && isHurt == false && canAttack == true)
        {
            timer += Time.deltaTime;
            if (timer >= 2.5f)
            {
                StartCoroutine("Shoot");
                timer = 0;
            }
            else
            {
                enemyState = "Idle";
            }
        }

        if (enemyLife == 0 && isDead == false && isHurt == false)
        {
            enemyState = "Death";
            
            isDead = true;
            GameObject.FindGameObjectWithTag("AttackRange").GetComponent<AttackRange>().cap++;
            capsule.enabled = false;
            //attackRangeScript.DesactivateCollider();
            GameObject.Find("Manager").GetComponent<managerText>().MushroomDeathSound();
            Invoke("Disappear", 3f);
        }
    }

    IEnumerator Shoot()
    {
        enemyState = "Attack";
        yield return new WaitForSeconds(0.5f);
        Instantiate(bullet, shootSpawner.position, Quaternion.identity);
    }

        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Sword" && isHurt == false && isDead == false)
        {
            isHurt = true;
            Debug.Log("ay");
            enemyLife--;
            timer = 0;
            enemyState = "Hurt";
            Invoke("IsnotHurt", 0.5f);
        }
    }

      private void IsnotHurt()
    {
        isHurt = false;
        enemyState = "Idle";
    }  

    private void Disappear()
    {
        Destroy(this.gameObject);
    }
}
