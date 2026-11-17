using UnityEngine;

public class ReplaceObject : MonoBehaviour
{
    public GameObject sphere1;
    public GameObject cube1;

    private void OnTriggerEnter(Collider other)
    {
        Instantiate(sphere1, transform.position, transform.rotation);
        Destroy(cube1);
    }
}