using UnityEngine;

public class WallCap : MonoBehaviour
{
    public BoxCollider2D box;
    public CircleCollider2D circle;
    private void OnTriggerEnter2D(Collider2D circle)
    {
        if(circle.CompareTag("Player"))
        {
            box.enabled = false;
        }
    }
}
