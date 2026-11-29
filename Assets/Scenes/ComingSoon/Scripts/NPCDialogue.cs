using UnityEngine;
using TMPro;
using System.Collections;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public string[] dialogueLines;
    public float displayTime = 3f;

    [Header("References")]
    public TextMeshProUGUI textDisplay;

    private int currentLine = 0;
    private bool playerInRange = false;
    private Coroutine dialogueCoroutine;

    void Start()
    {
        if (textDisplay != null)
        {
            textDisplay.text = "";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            StartDialogue();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            StopDialogue();
        }
    }

    void StartDialogue()
    {
        if (dialogueCoroutine == null && dialogueLines.Length > 0)
        {
            dialogueCoroutine = StartCoroutine(ShowDialogue());
        }
    }

    void StopDialogue()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }

        if (textDisplay != null)
        {
            textDisplay.text = "";
        }
    }

    IEnumerator ShowDialogue()
    {
        currentLine = 0;

        while (playerInRange)
        {
            textDisplay.text = dialogueLines[currentLine];

            yield return new WaitForSeconds(displayTime);

            currentLine = (currentLine + 1) % dialogueLines.Length;
        }

        dialogueCoroutine = null;
    }
}