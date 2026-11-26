using UnityEngine;

public class InspectObject : MonoBehaviour
{
    public Transform cameraTransform;
    public float inspectDistance = 1.5f;
    public float moveSpeed = 8f;

    private bool isInspecting;

    private void OnMouseDown()
    {
        isInspecting = !isInspecting;
    }

    private void Update()
    {
        if (isInspecting)
        {
            Vector3 targetPosition =
                cameraTransform.position +
                cameraTransform.forward * inspectDistance;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                Time.deltaTime * moveSpeed
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                cameraTransform.rotation,
                Time.deltaTime * moveSpeed
            );
        }
    }
}