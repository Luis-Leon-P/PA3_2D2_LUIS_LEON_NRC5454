using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetScene : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if( other.gameObject.name == "Player" )
        {
            // Reset the scene
            Resetscene();
        }
    }

    public void Resetscene()
    {
        Invoke("LoadScene", 1.5f);
    }

    private void LoadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
