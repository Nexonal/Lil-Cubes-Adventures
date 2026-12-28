using UnityEngine;

public class RopeEnd : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        RopeGrab player = collision.gameObject.GetComponent<RopeGrab>();

        if (player != null)
        {
            player.Attach(GetComponent<Rigidbody2D>());
        }
    }
}