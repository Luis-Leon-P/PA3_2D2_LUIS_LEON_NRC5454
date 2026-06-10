using UnityEngine;

public class Portal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject.FindGameObjectsWithTag("Manager")[0].GetComponent<managerText>().ChangeScene();
        }
    }
}
