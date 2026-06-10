using UnityEngine;

public class Diamond : MonoBehaviour
{
    private managerText managerScript;

    void Start()
    {
        managerScript = GameObject.Find("Manager").GetComponent<managerText>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            managerScript.AddPoints();
            Destroy(gameObject);
        }
    }
}
