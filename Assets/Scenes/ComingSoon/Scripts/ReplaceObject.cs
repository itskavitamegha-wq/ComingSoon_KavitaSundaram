using UnityEngine;

public class ReplaceObject : MonoBehaviour
{
    public GameObject original;
    public GameObject replacement;

    public Vector3 spawnOffset;

    private void OnTriggerEnter(Collider other)
    {
        Vector3 spawnPosition = transform.position + spawnOffset;

        Instantiate(replacement, spawnPosition, Quaternion.Euler(0f, -90f, 0f));
        Destroy(original);
    }
}