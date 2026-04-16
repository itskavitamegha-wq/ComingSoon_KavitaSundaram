using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public string[] dialogueLines;
    public float displayTime = 3f;

    [Header("References")]
    public TextMeshPro textDisplay;

    private int currentLine = 0;
    private bool playerInRange = false;
    private Coroutine dialogueCoroutine;

    void Start()
    {
        textDisplay.text = "";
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
        if (dialogueCoroutine == null)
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

        textDisplay.text = "";
    }

    System.Collections.IEnumerator ShowDialogue()
    {
        currentLine = 0;

        while (playerInRange)
        {
            textDisplay.text = dialogueLines[currentLine];

            yield return new WaitForSeconds(displayTime);

            currentLine = (currentLine + 1) % dialogueLines.Length;
        }
    }
}
