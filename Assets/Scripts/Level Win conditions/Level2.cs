using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2 : MonoBehaviour
{
    [SerializeField] private string nextScene;

    [Header("Outline Boxes")]
    [SerializeField] private Collider2D box1;
    [SerializeField] private Collider2D box2;
    [SerializeField] private Collider2D box3;

    private bool box1Filled;
    private bool box2Filled;
    private bool box3Filled;


    void Update()
    {
        bool box1Filled = HasCube(box1);
        bool box2Filled = HasCube(box2);
        bool box3Filled = HasCube(box3);

        if (box1Filled && box2Filled && box3Filled)
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    bool HasCube(Collider2D box)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            box.bounds.center,
            box.bounds.size,
            0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Cubes"))
                return true;
        }

        return false;
    }
}
