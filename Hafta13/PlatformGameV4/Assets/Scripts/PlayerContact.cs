using UnityEngine;

public class PlayerContact : MonoBehaviour
{
    public Transform spawnPoint;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0f, 0f);
            gameObject.transform.position = spawnPoint.position;
        }
    }
}
