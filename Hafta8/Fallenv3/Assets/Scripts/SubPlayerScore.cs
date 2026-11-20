using UnityEngine;

public class SubPlayerScore : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out ShapeScoreControl shape))
        {
            PlayerScoreControl.Instance.AddScore(shape.scoreValue);
            Destroy(collision.gameObject);
        }
    }
}
