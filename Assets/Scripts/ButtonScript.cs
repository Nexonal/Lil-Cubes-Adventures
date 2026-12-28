using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public float pressThreshold = -0.2f;
    public Transform visual;

    public bool IsPressed => isPressed;

    private Vector3 startPos;
    private bool isPressed;

    void Start()
    {
        startPos = visual.localPosition;
    }
    void Update()
    {
        float offset = visual.localPosition.y - startPos.y;

        if (!isPressed && offset < pressThreshold)
        {
            isPressed = true;
            Debug.Log(gameObject.name + " Pressed");
        }

        if (isPressed && offset > pressThreshold)
        {
            isPressed = false;
            Debug.Log(gameObject.name + " Released");
        }
    }
}
