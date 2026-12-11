using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    public GameObject throwableObject;
    public Transform barrel;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ThrowObject();
        }
    }
    void ThrowObject()
    {
        Instantiate(
            throwableObject,
            barrel.position,
            Quaternion.identity
            );
    }
}
