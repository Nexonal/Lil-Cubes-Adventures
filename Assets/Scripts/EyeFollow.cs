using UnityEngine;

public class EyeFollow : MonoBehaviour
{

    [SerializeField] private float maxDistance = 0.2f;

    private Vector3 initialLocalPos;

    private Transform parentTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        parentTransform = transform.parent;
        initialLocalPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 direction = (mouseWorldPos - transform.position).normalized;

        Vector3 offset = (Vector3)direction * maxDistance;

        transform.localPosition = initialLocalPos + offset;

    }
}
