using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1 : MonoBehaviour
{

    [SerializeField] private string nextScene;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cubes"))
        {
            SceneManager.LoadScene(nextScene);
        }
    }

}
