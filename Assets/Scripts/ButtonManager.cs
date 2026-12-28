using UnityEngine;

public class ButtonManager : MonoBehaviour
{

    [SerializeField] private ButtonScript button1;
    [SerializeField] private ButtonScript button2;
    [SerializeField] private ButtonScript button3;

    [SerializeField] private GameObject objectToDestroy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool Unlock_level;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!Unlock_level && button1.IsPressed && button2.IsPressed && button3.IsPressed)
        {
            Unlock_level = true;
            Destroy(objectToDestroy);
            Debug.Log("All buttons pressed!");
        }
        
    }
}
