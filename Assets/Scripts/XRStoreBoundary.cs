using UnityEngine;

public sealed class XRStoreBoundary : MonoBehaviour
{
    [SerializeField] private Transform trackedHead;
    [SerializeField] private Vector2 minBounds = new Vector2(-5.3f, -5.3f);
    [SerializeField] private Vector2 maxBounds = new Vector2(5.3f, 5.3f);

    private void LateUpdate()
    {
        if (trackedHead == null)
            return;

        Vector3 headPosition = trackedHead.position;
        Vector3 clampedPosition = new Vector3(
            Mathf.Clamp(headPosition.x, minBounds.x, maxBounds.x),
            headPosition.y,
            Mathf.Clamp(headPosition.z, minBounds.y, maxBounds.y));
        Vector3 correction = clampedPosition - headPosition;
        correction.y = 0f;
        transform.position += correction;
    }

    public void SetTrackedHead(Transform head)
    {
        trackedHead = head;
    }
}
