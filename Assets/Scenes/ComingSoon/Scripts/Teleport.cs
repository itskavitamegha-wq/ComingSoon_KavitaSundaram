using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Teleport : MonoBehaviour
{
    public Transform teleportPoint;
    public TMP_Text messageText;

    private bool playerNearby;
    private Transform player;

    private void Start()
    {
        messageText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            player = other.transform;

            messageText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            player = null;

            messageText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerNearby && Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame))
        {
            player.SetPositionAndRotation(
                teleportPoint.position,
                teleportPoint.rotation
            );

            playerNearby = false;
            player = null;

            messageText.gameObject.SetActive(false);
        }
    }
}