using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    public GameObject throwableObject;
    public Transform barrel;
    public GameObject throwedObject;
    public float bulletSpeed;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ThrowObject();
        }
        /* if (Input.GetKeyDown(KeyCode.T))
        {
            gameObject.transform.position = throwedObject.transform.position;
            Destroy(throwedObject);
        }
        if(Input.GetKeyDown(KeyCode.C))
        {
            throwedObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
            throwedObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        } */
    }
    void ThrowObject()
    {
        throwedObject = Instantiate(
            throwableObject,
            barrel.position,
            Quaternion.identity
            );
        throwedObject.GetComponent<Rigidbody2D>().AddForce(
                barrel.transform.forward * bulletSpeed
            );
    }
}
