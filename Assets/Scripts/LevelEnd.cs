using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("LEVEL COMPLETE!");
            // Later: show UI, load next scene, etc.
        }
    }
}