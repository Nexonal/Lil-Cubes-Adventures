using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUp : MonoBehaviour
{
    [SerializeField] private string nextScene;
    void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene(nextScene);
    }
}
