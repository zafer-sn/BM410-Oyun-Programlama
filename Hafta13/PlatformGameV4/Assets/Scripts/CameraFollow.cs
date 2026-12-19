using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform cameraT;
    public float cameraSpeed;
    public float xOffset, yOffset, zOffset;
    private void Update()
    {
        if(gameObject.transform.localScale.x == 1)
        {
            cameraT.position = CameraF(xOffset, yOffset, zOffset);
        } else
        {
            cameraT.position = CameraF(-xOffset, yOffset, zOffset);

        }

    }
    public Vector3 CameraF(float x, float y, float z)
    {
        return Vector3.Lerp(
            cameraT.position,
            new Vector3(
                gameObject.transform.position.x + x,
                gameObject.transform.position.y + y,
                gameObject.transform.position.z + z
                ),
            cameraSpeed
            );
    }
}
