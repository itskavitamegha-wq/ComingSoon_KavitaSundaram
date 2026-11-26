
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InspectObject : MonoBehaviour
{
    public Transform cameraTransform;
    public TMP_Text messageText;

    [Header("Messages")]
    public string pickupMessage = "Press ENTER to inspect";
    public string putDownMessage = "Press ENTER to put down";

    [Header("Inspection Settings")]
    public float inspectDistance = 1.5f;
    public float interactionDistance = 2f;
    public float moveSpeed = 8f;

    [Header("Object Position")]
    public float verticalOffset = -0.3f;
    public float horizontalOffset = 0f;

    private bool isInspecting;
    private bool returning;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private void Start()
    {
        if (cameraTransform == null)
        {
            Debug.LogError("Camera Transform is not assigned!");
            enabled = false;
            return;
        }

        originalPosition = transform.position;
        originalRotation = transform.rotation;

        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    private void Update()
    {
        float distance = Vector3.Distance(
            cameraTransform.position,
            transform.position
        );

        bool inRange = distance <= interactionDistance;

        if (messageText != null)
        {
            if (isInspecting)
            {
                messageText.text = putDownMessage;
                messageText.gameObject.SetActive(true);
            }
            else
            {
                messageText.text = pickupMessage;
                messageText.gameObject.SetActive(
                    inRange && !returning
                );
            }
        }

        if (Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (isInspecting)
            {
                isInspecting = false;
                returning = true;
            }
            else if (!returning && inRange)
            {
                isInspecting = true;
            }
        }

        if (isInspecting)
        {
            Vector3 targetPosition =
                cameraTransform.position +
                cameraTransform.forward * inspectDistance +
                cameraTransform.up * verticalOffset +
                cameraTransform.right * horizontalOffset;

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

        if (returning)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                originalPosition,
                Time.deltaTime * moveSpeed
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                originalRotation,
                Time.deltaTime * moveSpeed
            );

            if (Vector3.Distance(transform.position, originalPosition) < 0.01f &&
                Quaternion.Angle(transform.rotation, originalRotation) < 0.5f)
            {
                transform.position = originalPosition;
                transform.rotation = originalRotation;
                returning = false;
            }
        }
    }
}
