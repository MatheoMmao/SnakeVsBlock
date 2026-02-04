using UnityEngine;

public class MoveBodyPart : MonoBehaviour
{
    public Transform target;
    public float distanceRatio = 0.5f;
    public float OffsetY = 0.4f;

    private void LateUpdate()
    {
        Vector3 offset = transform.position  - target.position;

        offset.x -= offset.x * distanceRatio * Time.deltaTime;

        if (distanceRatio<=0)
        {
            offset.x = 0;
        }
        offset.y = -OffsetY;
        offset.z = 0;

        transform.position = target.position + offset;
    }
}
